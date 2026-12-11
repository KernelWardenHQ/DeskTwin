using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.Graphics.Canvas.UI.Xaml;
using System.Numerics;
using Windows.UI;

namespace DeskTwin.WinUI;

// خلفيات حية ورا صفحات التطبيق — لكل ثيم حركة مميزة تمامًا:
// DeskTwin بيتنفس بهدوء، الشفق بينساب أشرطة، Cosmic نجومه بتكبر
// وبتصغر، Codex شرايح بتفتح وبتقفل، وEmber جمره بيولّع وبيهدا.
// الرسم بـWin2D على CanvasAnimatedControl ورا كل حاجة، وأسطح
// الصفحات شفافة جزئيًا (مفتاح AppBackground) فالحركة بتتسرب منها.
// عقد مستويات الأنيميشن محترم: medium أبطأ، وlow لقطة ثابتة،
// وpower مفيش حركة خالص (لون الخلفية بس).
public static class AmbientBackground
{
    public static void Attach(CanvasAnimatedControl canvas)
    {
        canvas.IsFixedTimeStep = true;
        canvas.TargetElapsedTime = TimeSpan.FromMilliseconds(33);
        canvas.Draw += OnDraw;
        SyncPausedState(canvas);
    }

    // المستويات المنخفضة بتوقف الحلقة (لقطة ثابتة أو لون بس) —
    // بتتزامن من النافذة مع كل تنقّل وتحديث حالة.
    public static void SyncPausedState(CanvasAnimatedControl canvas)
    {
        try { canvas.Paused = MotionSettings.Level is "low" or "power"; }
        catch { }
    }

    private static void OnDraw(ICanvasAnimatedControl sender, CanvasAnimatedDrawEventArgs args)
    {
        try
        {
            var ds = args.DrawingSession;
            var size = sender.Size;
            var w = (float)size.Width;
            var h = (float)size.Height;
            if (w <= 0 || h <= 0) return;

            var dark = WinUIHelpers.CurrentTheme == Microsoft.UI.Xaml.ElementTheme.Dark;
            ds.FillRectangle(0, 0, w, h, WinUIHelpers.OpaqueColor("AppBackground"));
            if (MotionSettings.Level == "power") return;

            var speed = MotionSettings.Level == "medium" ? 0.6 : 1.0;
            var t = MotionSettings.Level == "low"
                ? 4.0
                : args.Timing.TotalTime.TotalSeconds * speed;

            var accent = WinUIHelpers.OpaqueColor("AccentFillColorDefaultBrush");
            var accent2 = WinUIHelpers.OpaqueColor("AccentFillColorSecondaryBrush");

            switch (AppTheme.CurrentId)
            {
                case "aurora": DrawAurora(sender, ds, w, h, t); break;
                case "cosmic": DrawCosmic(ds, w, h, t, accent); break;
                case "codex": DrawCodex(ds, w, h, t, accent); break;
                case "ember": DrawEmber(ds, w, h, t, accent, dark); break;
                default: DrawBreathing(ds, w, h, t, accent, accent2); break;
            }
        }
        catch { /* الخلفية تجميل — أي فشل فيها بيتلغي بهدوء */ }
    }

    private static Color WithAlpha(Color color, byte alpha) =>
        Color.FromArgb(alpha, color.R, color.G, color.B);

    // DeskTwin الأساسي: توهّجين بيتنفسوا ببطء (بيكبروا وبيهدوا).
    private static void DrawBreathing(CanvasDrawingSession ds, float w, float h, double t, Color accent, Color accent2)
    {
        var breath = 0.5 + 0.5 * Math.Sin(t * 0.45);
        var a1 = (byte)(10 + 12 * breath);
        var r1 = (float)(Math.Min(w, h) * (0.42 + 0.05 * breath));
        DrawGlowSimple(ds, new Vector2(w * 0.82f, h * 0.16f), r1, accent, a1);
        var breath2 = 0.5 + 0.5 * Math.Sin(t * 0.45 + Math.PI);
        var a2 = (byte)(8 + 10 * breath2);
        var r2 = (float)(Math.Min(w, h) * (0.36 + 0.04 * breath2));
        DrawGlowSimple(ds, new Vector2(w * 0.12f, h * 0.88f), r2, accent2, a2);
    }

    // توهج ناعم بطبقات دواير متحدة المركز (بديل خفيف عن الجراديانت).
    private static void DrawGlowSimple(CanvasDrawingSession ds, Vector2 center, float radius, Color color, byte alpha)
    {
        const int steps = 5;
        for (var i = steps; i >= 1; i--)
        {
            var r = radius * i / steps;
            var a = (byte)(alpha * (steps - i + 1) / steps);
            ds.FillCircle(center, r, WithAlpha(color, a));
        }
    }

    // الشفق: تلات أشرطة بتنساب زي موجات الشمال، ونجوم بتلمع.
    private static void DrawAurora(ICanvasAnimatedControl canvas, CanvasDrawingSession ds, float w, float h, double t)
    {
        var mint = Color.FromArgb(255, 47, 224, 176);
        var violet = Color.FromArgb(255, 124, 108, 240);
        var emerald = Color.FromArgb(255, 14, 164, 122);
        var ribbons = new[]
        {
            (yBase: 0.16, amp: 30.0, speed: 0.35, color: mint, alpha: (byte)22),
            (yBase: 0.30, amp: 42.0, speed: 0.26, color: emerald, alpha: (byte)16),
            (yBase: 0.44, amp: 26.0, speed: 0.44, color: violet, alpha: (byte)13),
        };
        for (var i = 0; i < ribbons.Length; i++)
        {
            var (yBase, amp, speed, color, alpha) = ribbons[i];
            using var builder = new CanvasPathBuilder(canvas);
            var baseY = (float)(h * yBase);
            builder.BeginFigure(new Vector2(-24, baseY));
            for (var x = -24f; x <= w + 24; x += 24)
            {
                var y = baseY
                    + (float)(Math.Sin(x * 0.006 + t * speed + i * 1.7) * amp)
                    + (float)(Math.Sin(x * 0.0023 - t * speed * 0.4) * amp * 0.6);
                builder.AddLine(new Vector2(x, y));
            }
            for (var x = w + 24; x >= -24; x -= 24)
            {
                var y = baseY + 150
                    + (float)(Math.Sin(x * 0.006 + t * speed + i * 1.7) * amp)
                    + (float)(Math.Sin(x * 0.0023 - t * speed * 0.4) * amp * 0.6);
                builder.AddLine(new Vector2(x, y));
            }
            builder.EndFigure(CanvasFigureLoop.Closed);
            using var geometry = CanvasGeometry.CreatePath(builder);
            ds.FillGeometry(geometry, WithAlpha(color, alpha));
        }
        // نجوم صغيرة بتلمع وبتختفي
        for (var i = 0; i < 26; i++)
        {
            var px = (float)(Hash(i, 1) * w);
            var py = (float)(Hash(i, 2) * h * 0.5);
            var tw = 0.5 + 0.5 * Math.Sin(t * 1.3 + i * 2.1);
            ds.FillCircle(px, py, 1.3f, WithAlpha(Color.FromArgb(255, 233, 251, 244), (byte)(30 + 70 * tw)));
        }
    }

    // Cosmic: سديم بيتنفس ونجوم بتكبر وبتصغر في مكانها.
    private static void DrawCosmic(CanvasDrawingSession ds, float w, float h, double t, Color accent)
    {
        var nebulaPulse = 0.5 + 0.5 * Math.Sin(t * 0.3);
        DrawGlowSimple(ds, new Vector2(w * 0.72f, h * 0.3f),
            (float)(Math.Min(w, h) * (0.5 + 0.06 * nebulaPulse)), accent, (byte)(12 + 8 * nebulaPulse));
        DrawGlowSimple(ds, new Vector2(w * 0.2f, h * 0.75f),
            (float)(Math.Min(w, h) * 0.34), Color.FromArgb(255, 14, 154, 167), 10);
        var star = Color.FromArgb(255, 245, 244, 255);
        for (var i = 0; i < 46; i++)
        {
            var px = (float)(Hash(i, 3) * w);
            var py = (float)(Hash(i, 4) * h);
            var grow = 0.65 + 0.35 * Math.Sin(t * 0.9 + i * 1.37);
            var r = (float)((1.0 + Hash(i, 5) * 1.6) * grow);
            var a = (byte)(40 + 90 * (0.5 + 0.5 * Math.Sin(t * 0.7 + i * 2.3)));
            ds.FillCircle(px, py, r, WithAlpha(star, a));
        }
    }

    // Codex: شرايح أفقية بتفتح وبتقفل زي ستارة طرفية، فوق شبكة خفيفة.
    private static void DrawCodex(CanvasDrawingSession ds, float w, float h, double t, Color accent)
    {
        for (var x = 0f; x < w; x += 64)
            ds.DrawLine(x, 0, x, h, WithAlpha(accent, 7), 1f);
        const int slats = 7;
        var bandH = h / slats;
        for (var i = 0; i < slats; i++)
        {
            var openness = 0.5 + 0.5 * Math.Sin(t * 0.55 + i * 0.95);
            var rectH = (float)(bandH * 0.92 * openness);
            var y = i * bandH + (bandH - rectH) / 2;
            ds.FillRectangle(0, y, w, rectH, WithAlpha(accent, 9));
            ds.FillRectangle(0, y + rectH - 1, w, 1, WithAlpha(accent, (byte)(26 + 30 * openness)));
        }
    }

    // Ember: جمر تحت بيولّع وبيهدا (نبضة مزدوجة)، وشرارات بتطلع لفوق.
    private static void DrawEmber(CanvasDrawingSession ds, float w, float h, double t, Color accent, bool dark)
    {
        var flare = 0.62 + 0.28 * Math.Sin(t * 0.7) + 0.10 * Math.Sin(t * 2.3);
        var baseAlpha = dark ? 34.0 : 20.0;
        DrawGlowSimple(ds, new Vector2(w * 0.5f, h * 1.02f),
            (float)(Math.Min(w, h) * 0.85 * flare), accent, (byte)(baseAlpha * flare));
        for (var i = 0; i < 10; i++)
        {
            var cycle = (t * (0.03 + Hash(i, 6) * 0.03) + Hash(i, 7)) % 1.0;
            var py = (float)(h - cycle * h * 0.62);
            var px = (float)(w * (0.3 + Hash(i, 8) * 0.4) + Math.Sin(t * 0.9 + i) * 14);
            var a = (byte)(90 * (1 - cycle));
            ds.FillCircle(px, py, (float)(1.4 + Hash(i, 9) * 1.6), WithAlpha(accent, a));
        }
    }

    // هاش ثابت من رقم العنصر — أماكن النجوم والشرارات ثابتة بين الفريمات.
    private static double Hash(int i, int salt)
    {
        var v = Math.Sin(i * 127.1 + salt * 311.7) * 43758.5453;
        return v - Math.Floor(v);
    }
}
