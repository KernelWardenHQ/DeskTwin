package com.desktwin.app.network

import android.content.ContentValues
import android.content.Context
import android.os.Build
import android.os.Environment
import android.provider.MediaStore
import androidx.core.content.FileProvider
import android.content.Intent
import android.net.Uri
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.async
import kotlinx.coroutines.awaitAll
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.withContext
import java.io.File
import java.io.FileOutputStream
import java.io.RandomAccessFile
import java.util.concurrent.atomic.AtomicLong
import java.net.SocketTimeoutException
import java.net.UnknownHostException

/**
 * بيدير تحميل ملف من الكمبيوتر لمساحة التليفون - نمطين:
 *   - مؤقت: يتحط في cache التطبيق، يتفتح فورًا بتطبيق مناسب لنوعه،
 *     وبيتمسح لما المستخدم يقفل التطبيق (دورة "افتحه وامسحه" الكاملة،
 *     مش بس تحميل بدون استخدام فعلي).
 *   - دائم: يتحط في مساحة التخزين العامة (Downloads) ويفضل موجود
 *     لحد ما المستخدم نفسه يمسحه يدويًا. القرار بحذف نسخة الكمبيوتر
 *     (نقل دائم حقيقي) مسؤولية الطرف المستدعي - DownloadManager نفسه
 *     بينزّل بس، ومايقرّرش حذف حاجة من الكمبيوتر.
 */
object DownloadManager {

    enum class DownloadType { TEMPORARY, PERMANENT }

    suspend fun downloadFile(
        context: Context,
        api: DeskTwinApi,
        token: String,
        fileId: Int,
        filePath: String,
        fileName: String,
        type: DownloadType,
        onProgress: (bytesRead: Long, totalBytes: Long) -> Unit = { _, _ -> }
    ): Result<File> = withContext(Dispatchers.IO) {
        // بيفرض إن كل عملية شبكة أو قرص هنا تتنفذ على IO thread بغض
        // النظر عن الـ dispatcher بتاع الطرف المستدعي (rememberCoroutineScope
        // شغالة افتراضيًا على Main.immediate، ومناسبة لاستدعاءات Retrofit
        // العادية، لكن FileOutputStream و copyTo عمليات I/O خام مش
        // بتاخد نفس الحماية - فكان بيبوظ بـ NetworkOnMainThreadException).
        // الدالة بقت مسؤولة عن أمان الـ threading بتاعها بنفسها، فأي مكان
        // تاني في التطبيق يستدعيها هيبقى آمن تلقائيًا من غير ما نغيّر حاجة
        // في مكان الاستدعاء.
        try {
            // التحميل بيتم دايمًا في ملف حقيقي على القرص الأول (fetchToFile)،
            // وبعدين التحميل الدائم على Android 10+ بيتنشر في MediaStore من
            // الملف ده - لأن التحميل المتوازي محتاج RandomAccessFile حقيقي
            // يكتب فيه كل اتصال عند إزاحته، وMediaStore مش بيدي كتابة عشوائية.
            val stagingFile = when {
                type == DownloadType.TEMPORARY -> File(context.cacheDir, fileName)
                Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q ->
                    File(context.cacheDir, ".desktwin-staging-$fileName")
                else -> {
                    // Fallback لـ Android 8/9 (API 26-28) بس - قبل إلزامية
                    // Scoped Storage، الوصول المباشر للمسار العام ده كان
                    // الطريقة الرسمية المتاحة أصلًا.
                    @Suppress("DEPRECATION")
                    val downloadsDir = Environment.getExternalStoragePublicDirectory(Environment.DIRECTORY_DOWNLOADS)
                    if (!downloadsDir.exists()) downloadsDir.mkdirs()
                    File(downloadsDir, fileName)
                }
            }

            fetchToFile(api, token, fileId, filePath, stagingFile, onProgress)

            if (type == DownloadType.PERMANENT && Build.VERSION.SDK_INT >= Build.VERSION_CODES.Q) {
                // Scoped Storage (Android 10+): النشر في MediaStore بيخلي
                // الملف يظهر فعليًا في مجلد Downloads العام المشترك (زي أي
                // تطبيق تحميل عادي)، مش في مساحة خاصة بالتطبيق محدش شايفها
                // غير التطبيق نفسه.
                val resolver = context.contentResolver
                val values = ContentValues().apply {
                    put(MediaStore.Downloads.DISPLAY_NAME, fileName)
                    put(MediaStore.Downloads.IS_PENDING, 1)
                }
                val collection = MediaStore.Downloads.EXTERNAL_CONTENT_URI
                val itemUri = resolver.insert(collection, values)
                    ?: return@withContext Result.failure(Exception("مقدرناش نجهّز مكان الحفظ في Downloads"))

                resolver.openOutputStream(itemUri)?.use { output ->
                    stagingFile.inputStream().use { input -> input.copyTo(output, bufferSize = COPY_BUFFER_BYTES) }
                } ?: return@withContext Result.failure(Exception("مقدرناش نفتح ملف الحفظ في Downloads"))

                values.clear()
                values.put(MediaStore.Downloads.IS_PENDING, 0)
                resolver.update(itemUri, values, null, null)
                stagingFile.delete()

                // بعد الحفظ في MediaStore، بنرجّع نسخة File محلية للتوافق مع
                // باقي التدفق (رسالة "اتحفظ باسم..." وواجهة FileDetailsScreen)
                // - الملف الحقيقي المرئي للمستخدم هو اللي في MediaStore فعلاً.
                return@withContext Result.success(File(fileName))
            }

            Result.success(stagingFile)
        } catch (e: HttpDownloadException) {
            // رسالة واضحة فيها كود الخطأ الفعلي من السيرفر (401 توكن غير
            // صالح، 404 الملف اتمسح، 403 برّه النطاق المسموح، إلخ) - بدل ما
            // نسيب المستخدم قدام "فشل التحميل" من غير أي تفاصيل.
            Result.failure(Exception(
                "الكمبيوتر رفض الطلب (كود ${e.code})" +
                if (!e.errorBody.isNullOrBlank()) ": ${e.errorBody}" else ""
            ))
        } catch (e: SocketTimeoutException) {
            Result.failure(Exception("الاتصال استغرق وقت طويل جدًا - الملف كبير أو الشبكة بطيئة. جرّب تاني"))
        } catch (e: UnknownHostException) {
            Result.failure(Exception("مقدرناش نوصل للكمبيوتر - تأكد إنك على نفس شبكة الواي فاي"))
        } catch (e: Exception) {
            // آخر حل: نطبع اسم نوع الاستثناء نفسه لو مالوش message واضح،
            // عشان الرسالة النهائية ماتفضلش فاضية أو "فشل التحميل" جنيريك
            // من غير أي معلومة مفيدة للتشخيص.
            val detail = e.message ?: e.javaClass.simpleName
            Result.failure(Exception("فشل التحميل: $detail"))
        }
    }

    private const val PARALLEL_SEGMENTS = 4
    private const val MIN_PARALLEL_BYTES = 16L * 1024 * 1024
    private const val MIN_SEGMENT_BYTES = 4L * 1024 * 1024
    private const val COPY_BUFFER_BYTES = 1024 * 1024

    /** خطأ HTTP من السيرفر - بيحمل الكود ونص الرد عشان رسالة موحّدة للمستخدم. */
    private class HttpDownloadException(val code: Int, val errorBody: String?) :
        Exception("HTTP $code")

    /**
     * بيملأ [target] بمحتوى الملف: متوازيًا لو السيرفر بيدعم Range والملف
     * كبير كفاية، وغير كده باتصال واحد زي التحميل الأصلي بالظبط. كل
     * الاتصالات بتعدي بنفس التوكن ونفس الشهادة المثبتة - التوازي بيغيّر
     * عدد الاتصالات بس، مش أي فحص أمان.
     */
    private suspend fun fetchToFile(
        api: DeskTwinApi,
        token: String,
        fileId: Int,
        filePath: String,
        target: File,
        onProgress: (bytesRead: Long, totalBytes: Long) -> Unit
    ) {
        val total = probeTotalSize(api, token, fileId, filePath)
        if (total != null && total >= MIN_PARALLEL_BYTES) {
            val segments = segmentRanges(total)
            if (segments.size > 1) {
                downloadSegments(api, token, fileId, filePath, target, segments, total, onProgress)
                return
            }
        }
        downloadSingle(api, token, fileId, filePath, target, onProgress)
    }

    /** بيسأل عن أول بايت بس (Range: bytes=0-0) ويرجع الحجم الكلي من Content-Range، أو null لو السيرفر مش بيدعم Range. */
    private suspend fun probeTotalSize(
        api: DeskTwinApi,
        token: String,
        fileId: Int,
        filePath: String
    ): Long? {
        return try {
            val response = if (fileId > 0) {
                api.getFileContentRange(token, fileId, "bytes=0-0")
            } else {
                api.getFileContentByPathRange(token, filePath, "bytes=0-0")
            }
            try {
                if (response.code() != 206) return null
                val contentRange = response.headers()["Content-Range"] ?: return null
                contentRange.substringAfterLast('/').toLongOrNull()
            } finally {
                response.body()?.close()
            }
        } catch (e: kotlinx.coroutines.CancellationException) {
            throw e
        } catch (e: Exception) {
            null
        }
    }

    /** بيقسم [total] لقطاعات متوازية - كل قطاع 4MiB على الأقل عشان التوازي يستاهل تكلفته. */
    private fun segmentRanges(total: Long): List<Pair<Long, Long>> {
        val count = minOf(PARALLEL_SEGMENTS.toLong(), maxOf(1L, total / MIN_SEGMENT_BYTES)).toInt()
        if (count <= 1) return listOf(0L to total - 1)
        val size = total / count
        return (0 until count).map { index ->
            val start = index * size
            val end = if (index == count - 1) total - 1 else start + size - 1
            start to end
        }
    }

    /** بيحمّل كل القطاعات في نفس الوقت، وكل اتصال بيكتب عند إزاحته في نفس الملف. */
    private suspend fun downloadSegments(
        api: DeskTwinApi,
        token: String,
        fileId: Int,
        filePath: String,
        target: File,
        segments: List<Pair<Long, Long>>,
        total: Long,
        onProgress: (bytesRead: Long, totalBytes: Long) -> Unit
    ) = coroutineScope {
        RandomAccessFile(target, "rw").use { it.setLength(total) }
        val downloaded = AtomicLong(0)
        val jobs = segments.map { (start, end) ->
            async(Dispatchers.IO) {
                val response = if (fileId > 0) {
                    api.getFileContentRange(token, fileId, "bytes=$start-$end")
                } else {
                    api.getFileContentByPathRange(token, filePath, "bytes=$start-$end")
                }
                if (!response.isSuccessful) {
                    throw HttpDownloadException(response.code(), response.errorBody()?.string())
                }
                val body = response.body()
                    ?: throw Exception("الكمبيوتر رد بنجاح لكن من غير أي محتوى فعلي للملف")
                var segmentBytes = 0L
                RandomAccessFile(target, "rw").use { raf ->
                    raf.seek(start)
                    body.byteStream().use { input ->
                        val buffer = ByteArray(COPY_BUFFER_BYTES)
                        while (true) {
                            val read = input.read(buffer)
                            if (read < 0) break
                            raf.write(buffer, 0, read)
                            segmentBytes += read
                            onProgress(downloaded.addAndGet(read.toLong()), total)
                        }
                    }
                }
                check(segmentBytes == end - start + 1) {
                    "جزء التحميل وصل ناقص: $segmentBytes من ${end - start + 1} بايت"
                }
            }
        }
        jobs.awaitAll()
        check(target.length() == total) { "حجم الملف بعد التجميع مش مطابق لحجم السيرفر" }
    }

    /** التحميل الأصلي باتصال واحد - بيستخدم الـ progress listener بتاع Retrofit زي ما هو. */
    private suspend fun downloadSingle(
        api: DeskTwinApi,
        token: String,
        fileId: Int,
        filePath: String,
        target: File,
        onProgress: (bytesRead: Long, totalBytes: Long) -> Unit
    ) {
        val response = if (fileId > 0) {
            api.getFileContent(token, fileId, onProgress)
        } else {
            api.getFileContentByPath(token, filePath, onProgress)
        }
        if (!response.isSuccessful) {
            throw HttpDownloadException(response.code(), response.errorBody()?.string())
        }
        val body = response.body()
            ?: throw Exception("الكمبيوتر رد بنجاح لكن من غير أي محتوى فعلي للملف")
        body.byteStream().use { input ->
            FileOutputStream(target).use { output ->
                input.copyTo(output, bufferSize = COPY_BUFFER_BYTES)
            }
        }
    }

    /**
     * بيفتح الملف اللي اتحمّل بتطبيق مناسب لنوعه (viewer, PDF reader, إلخ)
     * عن طريق FileProvider - محتاج <provider> معرّف في AndroidManifest.xml
     * وملف file_paths.xml (راجع res/xml/file_paths.xml المرفق).
     */
    fun openDownloadedFile(context: Context, file: File): Result<Unit> {
        return try {
            val uri: Uri = FileProvider.getUriForFile(
                context, context.packageName + ".fileprovider", file
            )
            val mimeType = context.contentResolver.getType(uri) ?: "*/*"
            val intent = Intent(Intent.ACTION_VIEW).apply {
                setDataAndType(uri, mimeType)
                addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION)
                addFlags(Intent.FLAG_ACTIVITY_NEW_TASK)
            }
            context.startActivity(intent)
            Result.success(Unit)
        } catch (e: Exception) {
            Result.failure(Exception("مفيش تطبيق على التليفون يقدر يفتح النوع ده من الملفات"))
        }
    }

    /** بيمسح النسخة المؤقتة - يُستدعى لما المستخدم يرجع من شاشة تفاصيل الملف بعد الفتح المؤقت. */
    fun deleteTemporaryFile(file: File) {
        if (file.exists()) {
            file.delete()
        }
    }
}
