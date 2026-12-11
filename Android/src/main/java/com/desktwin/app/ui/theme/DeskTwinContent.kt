package com.desktwin.app.ui.theme

import androidx.compose.animation.AnimatedContent
import androidx.compose.animation.AnimatedVisibility
import androidx.compose.animation.expandVertically
import androidx.compose.animation.fadeIn
import androidx.compose.animation.fadeOut
import androidx.compose.animation.shrinkVertically
import androidx.compose.animation.core.tween
import androidx.compose.animation.togetherWith
import androidx.compose.runtime.Composable
import androidx.compose.ui.Modifier

/**
 * حركات المحتوى داخل الشاشة الواحدة (ظهور/اختفاء أقسام وتبديل حالات).
 * انتقالات الشاشات نفسها موجودة في MainActivity بنظام أغنى حسب كل ثيم؛
 * هنا الحركة أخف عشان تناسب تغييرات بتحصل جوه الشاشة، ومدتها بتتدرج
 * مع motionScale بتاعة الثيم، وبتتلغي تمامًا مع تقليل الحركة.
 */
private fun contentMotionDuration(baseMs: Int, motionScale: Float, reduceMotion: Boolean, level: String): Int =
    if (reduceMotion || level == "power") 0
    else (baseMs * motionScale * motionLevelDurationScale(level)).toInt().coerceAtLeast(1)

@Composable
fun DeskTwinVisibility(
    visible: Boolean,
    modifier: Modifier = Modifier,
    content: @Composable () -> Unit
) {
    val preset = LocalDeskTwinThemePreset.current
    val reduceMotion = LocalDeskTwinReduceMotion.current
    val duration = contentMotionDuration(240, preset.motionScale, reduceMotion, LocalMotionLevel.current)
    AnimatedVisibility(
        visible = visible,
        modifier = modifier,
        enter = fadeIn(tween(duration)) + expandVertically(tween(duration)),
        exit = fadeOut(tween(duration)) + shrinkVertically(tween(duration))
    ) { content() }
}

@Composable
fun <T> DeskTwinContent(
    targetState: T,
    modifier: Modifier = Modifier,
    content: @Composable (T) -> Unit
) {
    val preset = LocalDeskTwinThemePreset.current
    val reduceMotion = LocalDeskTwinReduceMotion.current
    val duration = contentMotionDuration(220, preset.motionScale, reduceMotion, LocalMotionLevel.current)
    AnimatedContent(
        targetState = targetState,
        modifier = modifier,
        transitionSpec = { fadeIn(tween(duration)) togetherWith fadeOut(tween(duration)) },
        label = "DeskTwinContent"
    ) { state -> content(state) }
}
