package com.desktwin.app.ui.screens

import androidx.compose.animation.AnimatedVisibility
import androidx.compose.animation.core.animateFloatAsState
import androidx.compose.animation.core.tween
import androidx.compose.animation.fadeIn
import androidx.compose.animation.slideInVertically
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material.icons.automirrored.filled.DriveFileMove
import androidx.compose.material.icons.filled.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import com.desktwin.app.ui.theme.*

/**
 * السيناريو الكامل اللي بتحقق هنا (زي ما اتفقنا):
 *   1. المستخدم يختار ملف من تخزين التليفون
 *   2. يختار: يتنسخ ويفضل في التليفون / يتنسخ ويتمسح من التليفون (تحويل لـ metadata) / معلومات بس
 *   3. الملف بيدخل قائمة الانتظار بحالة "في انتظار الموافقة" ومبيترفعش
 *      لوحده - المستخدم يدوس "بدء الإرسال" لكل ملف أو "الموافقة على الكل"
 *   4. اللي يفعّل إعداد "بدء الإرسال تلقائيًا عند الاتصال" بترجع له
 *      الطريقة القديمة: الرفع يبدأ أول ما الكمبيوتر يتصل
 *   5. الرفع المتزامن بسقف 10 ملفات في نفس الوقت، والباقي يستنى دوره
 */

enum class UploadMode {
    COPY_KEEP_BOTH,   // يتنسخ للكمبيوتر ويفضل على التليفون
    COPY_AND_DELETE,  // يتنسخ للكمبيوتر ويتمسح من التليفون (يتحول metadata)
    SET_AS_WALLPAPER,
}

data class PendingUpload(
    val fileName: String,
    val sizeBytes: Long,
    val mode: UploadMode,
    val status: UploadStatus,
    val progressFraction: Float = 0f,  // 0.0 - 1.0، بيتحدث لحظيًا أثناء الرفع الفعلي
    val etaLabel: String? = null       // "باقي حوالي 30 ثانية" - null لو لسه مبيناش نقيس السرعة
    ,val paused: Boolean = false,
    val speedLabel: String? = null
)

enum class UploadStatus {
    WAITING_FOR_CONNECTION,  // مستني الكمبيوتر يبقى متاح على الشبكة
    WAITING_TO_START,        // في القائمة ومستني موافقة المستخدم لبدء الإرسال
    UPLOADING,
    WAITING_APPROVAL,        // الاسم متكرر واختار المستخدم استبدال - مستني موافقة الكمبيوتر
    DONE,
    FAILED
}

@Composable
fun UploadScreen(
    isConnected: Boolean,
    targetFolderLabel: String,
    pendingUploads: List<PendingUpload>,
    onPickFileClick: (UploadMode) -> Unit,
    onChangeTargetFolderClick: () -> Unit,
    onBackClick: () -> Unit,
    onTogglePause: (String) -> Unit,
    autoStartEnabled: Boolean,
    onToggleAutoStart: (Boolean) -> Unit,
    onStartUpload: (String) -> Unit,
    onApproveAll: () -> Unit
) {
    Column(modifier = Modifier.fillMaxSize().background(MaterialTheme.colorScheme.background)) {

        Row(
            modifier = Modifier
                .fillMaxWidth()
                .background(MaterialTheme.colorScheme.surface)
                .padding(horizontal = 8.dp, vertical = 12.dp),
            verticalAlignment = Alignment.CenterVertically
        ) {
            IconButton(onClick = onBackClick) {
                Icon(Icons.AutoMirrored.Filled.ArrowBack, contentDescription = tr("رجوع", "Back"))
            }
            Text(tr("إرسال ملف للكمبيوتر", "Send files to computer"), style = MaterialTheme.typography.titleMedium)
        }

        BoxWithConstraints(modifier = Modifier.fillMaxWidth().weight(1f)) {
        Column(
            modifier = Modifier
                .align(Alignment.TopCenter)
                .widthIn(max = 760.dp)
                .fillMaxWidth()
                .verticalScroll(rememberScrollState())
                .padding(horizontal = if (maxWidth >= 600.dp) 32.dp else 20.dp, vertical = 20.dp)
        ) {

            // حالة الاتصال - مهمة جدًا هنا عشان توضح للمستخدم هل الرفع هيحصل فورًا ولا لأ
            ConnectionBanner(isConnected, autoStartEnabled)

            Spacer(modifier = Modifier.height(16.dp))

            // مكان الحفظ على الكمبيوتر
            DeskTwinCard(modifier = Modifier.fillMaxWidth().clickable { onChangeTargetFolderClick() }) {
                Row(
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Icon(Icons.Default.Folder, contentDescription = null, tint = WarningOrange)
                    Spacer(modifier = Modifier.width(10.dp))
                    Column(modifier = Modifier.weight(1f)) {
                        Text(tr("هيتحفظ في", "Save to"), style = MaterialTheme.typography.labelSmall, color = MaterialTheme.colorScheme.onSurfaceVariant)
                        Text(targetFolderLabel, style = MaterialTheme.typography.bodyLarge)
                    }
                    Icon(Icons.Default.ChevronRight, contentDescription = null, tint = MaterialTheme.colorScheme.onSurfaceVariant)
                }
            }

            Spacer(modifier = Modifier.height(20.dp))

            Text(tr("اختار ملف من تخزين التليفون:", "Choose a file from phone storage:"), style = MaterialTheme.typography.titleMedium, fontWeight = FontWeight.SemiBold)
            Spacer(modifier = Modifier.height(10.dp))

            // خيار 1: انسخ واحتفظ بنسخة في التليفون كمان
            UploadOptionCard(
                icon = Icons.Default.ContentCopy,
                title = tr("انسخ للكمبيوتر واحتفظ بالملف عندي", "Copy to computer and keep on phone"),
                subtitle = tr("الملف هيفضل موجود على التليفون زي ما هو", "Keep the original file on the phone."),
                onClick = { onPickFileClick(UploadMode.COPY_KEEP_BOTH) }
            )

            Spacer(modifier = Modifier.height(10.dp))

            // خيار 2: انقل (احذف من التليفون بعد الرفع، حوّله metadata)
            UploadOptionCard(
                icon = Icons.AutoMirrored.Filled.DriveFileMove,
                title = tr("انقل للكمبيوتر وفضّي مساحة عندي", "Move to computer and free phone storage"),
                subtitle = tr("بعد الرفع، هيتحول لمعلومات بس على التليفون - مساحته الحقيقية هتتفضى", "After upload, keep file details on the phone and remove its local copy."),
                onClick = { onPickFileClick(UploadMode.COPY_AND_DELETE) }
            )

            Spacer(modifier = Modifier.height(10.dp))
            UploadOptionCard(
                icon = Icons.Default.Wallpaper,
                title = tr("ارفع الصورة وعيّنها خلفية", "Upload image and set as wallpaper"),
                subtitle = tr("ترفع للكمبيوتر ثم تصبح خلفية سطح المكتب تلقائيًا", "Upload it to the computer and set it as the desktop wallpaper."),
                onClick = { onPickFileClick(UploadMode.SET_AS_WALLPAPER) }
            )

            DeskTwinVisibility(visible = pendingUploads.isNotEmpty()) {
                Spacer(modifier = Modifier.height(24.dp))
                Row(verticalAlignment = Alignment.CenterVertically) {
                    Text(tr("مركز النقل", "Transfer queue"), style = MaterialTheme.typography.titleMedium, fontWeight = FontWeight.SemiBold)
                    Spacer(modifier = Modifier.width(8.dp))
                    Surface(
                        shape = RoundedCornerShape(50),
                        color = MaterialTheme.colorScheme.primaryContainer
                    ) {
                        Text(
                            "${pendingUploads.size}",
                            modifier = Modifier.padding(horizontal = 9.dp, vertical = 3.dp),
                            style = MaterialTheme.typography.labelSmall,
                            color = MaterialTheme.colorScheme.onPrimaryContainer
                        )
                    }
                }
                Spacer(modifier = Modifier.height(8.dp))

                Row(verticalAlignment = Alignment.CenterVertically) {
                    Column(modifier = Modifier.weight(1f)) {
                        Text(tr("بدء الإرسال تلقائيًا عند الاتصال", "Start sending automatically when connected"), style = MaterialTheme.typography.bodyMedium)
                        Text(tr("مقفول افتراضيًا - الملفات تستنى موافقتك", "Off by default — files wait for your approval"), style = MaterialTheme.typography.labelSmall, color = MaterialTheme.colorScheme.onSurfaceVariant)
                    }
                    Switch(checked = autoStartEnabled, onCheckedChange = onToggleAutoStart)
                }

                if (pendingUploads.any { it.status == UploadStatus.WAITING_TO_START }) {
                    Spacer(modifier = Modifier.height(8.dp))
                    Button(onClick = onApproveAll, modifier = Modifier.fillMaxWidth()) {
                        Icon(Icons.Default.PlayArrow, contentDescription = null)
                        Spacer(modifier = Modifier.width(6.dp))
                        Text(tr("الموافقة على الكل وبدء الإرسال", "Approve all and start sending"))
                    }
                    Spacer(modifier = Modifier.height(8.dp))
                }

                pendingUploads.forEach { upload ->
                    AnimatedQueueRow(upload, onTogglePause, onStartUpload)
                    Spacer(modifier = Modifier.height(6.dp))
                }
            }
        }
        }
    }
}

@Composable
private fun ConnectionBanner(isConnected: Boolean, autoStartEnabled: Boolean) {
    val (bgColor, icon, message) = if (isConnected) {
        if (autoStartEnabled) {
            Triple(SuccessGreen.copy(alpha = 0.1f), Icons.Default.CheckCircle, tr("الكمبيوتر متصل - الملف هيترفع فورًا", "Computer connected — the file will upload now."))
        } else {
            Triple(SuccessGreen.copy(alpha = 0.1f), Icons.Default.CheckCircle, tr("الكمبيوتر متصل - الملفات هتستنى موافقتك لبدء الإرسال", "Computer connected — files will wait for your approval to start sending."))
        }
    } else {
        if (autoStartEnabled) {
            Triple(WarningOrange.copy(alpha = 0.1f), Icons.Default.Schedule, tr("الكمبيوتر مش متصل دلوقتي - الملف هيترفع تلقائيًا أول ما تتصل بنفس شبكته", "Computer is offline — the file will upload automatically when it reconnects to the same network."))
        } else {
            Triple(WarningOrange.copy(alpha = 0.1f), Icons.Default.Schedule, tr("الكمبيوتر مش متصل دلوقتي - الملفات هتستنى الاتصال وموافقتك لبدء الإرسال", "Computer is offline — files will wait for the connection and your approval to start sending."))
        }
    }

    Surface(shape = RoundedCornerShape(10.dp), color = bgColor, modifier = Modifier.fillMaxWidth()) {
        Row(modifier = Modifier.padding(12.dp), verticalAlignment = Alignment.CenterVertically) {
            Icon(icon, contentDescription = null, tint = if (isConnected) SuccessGreen else WarningOrange, modifier = Modifier.size(18.dp))
            Spacer(modifier = Modifier.width(8.dp))
            Text(message, style = MaterialTheme.typography.bodyMedium, color = MaterialTheme.colorScheme.onSurface)
        }
    }
}

@Composable
private fun UploadOptionCard(
    icon: androidx.compose.ui.graphics.vector.ImageVector,
    title: String,
    subtitle: String,
    onClick: () -> Unit
) {
    DeskTwinCard(modifier = Modifier.fillMaxWidth().clickable { onClick() }) {
        Row(verticalAlignment = Alignment.CenterVertically) {
            Icon(icon, contentDescription = null, tint = MaterialTheme.colorScheme.primary, modifier = Modifier.size(26.dp))
            Spacer(modifier = Modifier.width(12.dp))
            Column {
                Text(title, style = MaterialTheme.typography.bodyLarge, fontWeight = FontWeight.Medium)
                Text(subtitle, style = MaterialTheme.typography.labelSmall, color = MaterialTheme.colorScheme.onSurfaceVariant)
            }
        }
    }
}

@Composable
private fun AnimatedQueueRow(upload: PendingUpload, onTogglePause: (String) -> Unit, onStartUpload: (String) -> Unit) {
    // دخول ناعم لكل صف جديد في مركز النقل. الخروج بيحصل مع تحديث
    // القائمة نفسها، فالحركة هنا للدخول بس عشان منغيّرش بنية القائمة.
    var visible by remember(upload.fileName) { mutableStateOf(false) }
    LaunchedEffect(upload.fileName) { visible = true }
    AnimatedVisibility(
        visible = visible,
        enter = fadeIn(tween(240)) + slideInVertically(tween(240)) { it / 6 }
    ) {
        PendingUploadRow(upload, onTogglePause, onStartUpload)
    }
}

@Composable
private fun PendingUploadRow(upload: PendingUpload, onTogglePause: (String) -> Unit, onStartUpload: (String) -> Unit) {
    // تنعيم شريط التقدم: النسبة بتتحرك بسلاسة بين تحديثات الشبكة
    // بدل ما تقفز مع كل callback
    val displayedProgress by animateFloatAsState(
        targetValue = upload.progressFraction.coerceIn(0f, 1f),
        animationSpec = tween(300),
        label = "uploadProgress"
    )

    DeskTwinCard(modifier = Modifier.fillMaxWidth()) {
        Column {
            Row(verticalAlignment = Alignment.CenterVertically) {
                Column(modifier = Modifier.weight(1f)) {
                    Text(upload.fileName, style = MaterialTheme.typography.bodyMedium)
                    Text(statusLabel(upload.status), style = MaterialTheme.typography.labelSmall, color = MaterialTheme.colorScheme.onSurfaceVariant)
                }
                when (upload.status) {
                    UploadStatus.WAITING_FOR_CONNECTION -> Icon(Icons.Default.Schedule, contentDescription = null, tint = WarningOrange)
                    UploadStatus.WAITING_TO_START -> Icon(Icons.Default.PlayCircle, contentDescription = null, tint = MaterialTheme.colorScheme.primary)
                    UploadStatus.UPLOADING -> Text(
                        "${(displayedProgress * 100).toInt()}%",
                        style = MaterialTheme.typography.labelMedium, color = MaterialTheme.colorScheme.primary
                    )
                    UploadStatus.WAITING_APPROVAL -> Icon(Icons.Default.HourglassEmpty, contentDescription = null, tint = WarningOrange)
                    UploadStatus.DONE -> Icon(Icons.Default.CheckCircle, contentDescription = null, tint = SuccessGreen)
                    UploadStatus.FAILED -> Icon(Icons.Default.Error, contentDescription = null, tint = ErrorRed)
                }
                if (upload.status == UploadStatus.WAITING_TO_START) {
                    TextButton(onClick = { onStartUpload(upload.fileName) }) { Text(tr("بدء الإرسال", "Start sending")) }
                }
                if (upload.status == UploadStatus.UPLOADING || upload.paused) {
                    TextButton(onClick = { onTogglePause(upload.fileName) }) { Text(if (upload.paused) tr("استكمال", "Resume") else tr("إيقاف", "Pause")) }
                }
            }
            if (upload.status == UploadStatus.UPLOADING) {
                Text(tr("التقدم: ${(displayedProgress * 100).toInt()}%", "Progress: ${(displayedProgress * 100).toInt()}%"), style = MaterialTheme.typography.labelSmall, color = MaterialTheme.colorScheme.primary)
                LinearProgressIndicator(
                    progress = { displayedProgress },
                    modifier = Modifier.fillMaxWidth().padding(top = 6.dp)
                )
                val transferStats = listOfNotNull(upload.speedLabel, upload.etaLabel).joinToString(" · ")
                if (transferStats.isNotEmpty()) {
                    Spacer(modifier = Modifier.height(4.dp))
                    Text(transferStats, style = MaterialTheme.typography.labelSmall, color = MaterialTheme.colorScheme.onSurfaceVariant)
                }
            }
        }
    }
}

@Composable
private fun statusLabel(status: UploadStatus): String = when (status) {
    UploadStatus.WAITING_FOR_CONNECTION -> tr("مستني اتصال بالكمبيوتر", "Waiting for computer")
    UploadStatus.WAITING_TO_START -> tr("في انتظار موافقتك لبدء الإرسال", "Waiting for your approval to start sending")
    UploadStatus.UPLOADING -> tr("بيترفع دلوقتي...", "Uploading…")
    UploadStatus.WAITING_APPROVAL -> tr("مستني موافقتك على الاستبدال في الكمبيوتر", "Waiting for replacement approval on computer")
    UploadStatus.DONE -> tr("اترفع بنجاح", "Uploaded successfully")
    UploadStatus.FAILED -> tr("فشل - هيتعاد المحاولة", "Failed — will retry")
}
