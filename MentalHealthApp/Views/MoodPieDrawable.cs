using Microsoft.Maui.Graphics;

namespace MentalHealthApp.Views
{
    /// <summary>
    /// Custom MAUI IDrawable that renders a donut pie chart.
    /// Uses PathF + trigonometry instead of FillArc to guarantee correct slice rendering.
    /// Screen coordinate system: -90° = 12 o'clock, angles increase clockwise.
    /// </summary>
    public class MoodPieDrawable : IDrawable
    {
        public List<(string Emoji, string Label, Color ChartColor, double Percentage)> Slices { get; set; } = new();

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            float cx = dirtyRect.Width / 2f;
            float cy = dirtyRect.Height / 2f;
            float radius = Math.Min(cx, cy) - 16f;

            if (Slices.Count == 0 || radius <= 0)
            {
                canvas.FontColor = Colors.Gray;
                canvas.FontSize = 14;
                canvas.DrawString(
                    "Log your first mood on the Home page!",
                    dirtyRect.Left, dirtyRect.Top, dirtyRect.Width, dirtyRect.Height,
                    HorizontalAlignment.Center, VerticalAlignment.Center);
                return;
            }

            // ── Draw slices using polygon paths (avoids FillArc angle ambiguity) ──
            float currentDeg = -90f;  // start at 12 o'clock

            foreach (var slice in Slices)
            {
                float sweep   = (float)(slice.Percentage / 100.0 * 360.0);
                float endDeg  = currentDeg + sweep;

                DrawSlice(canvas, cx, cy, radius, currentDeg, endDeg, slice.ChartColor);

                currentDeg = endDeg;
            }

            // ── White donut hole ──
            float inner = radius * 0.52f;
            canvas.FillColor = Colors.White;
            canvas.FillCircle(cx, cy, inner);

            // ── Center labels ──
            canvas.FontColor = Color.FromArgb("#4A90E2");
            canvas.FontSize  = 15;
            canvas.DrawString("Mood",
                cx - inner, cy - 14, inner * 2, 20,
                HorizontalAlignment.Center, VerticalAlignment.Center);

            canvas.FontColor = Colors.Gray;
            canvas.FontSize  = 11;
            canvas.DrawString("Breakdown",
                cx - inner, cy + 4, inner * 2, 20,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        /// <summary>
        /// Draws a single pie slice as a closed polygon path.
        /// Angles are in degrees; 0° = 3 o'clock, positive = clockwise (screen coords).
        /// </summary>
        private static void DrawSlice(ICanvas canvas,
            float cx, float cy, float radius,
            float startDeg, float endDeg, Color color)
        {
            var path = new PathF();

            // Center of the circle
            path.MoveTo(cx, cy);

            // Step every 1° for a smooth arc
            int steps = Math.Max(1, (int)MathF.Abs(endDeg - startDeg));
            float stepSize = (endDeg - startDeg) / steps;

            for (int i = 0; i <= steps; i++)
            {
                float deg = startDeg + i * stepSize;
                float rad = deg * MathF.PI / 180f;
                // Standard screen-coord circle: +y is downward, angles clockwise
                path.LineTo(cx + radius * MathF.Cos(rad),
                            cy + radius * MathF.Sin(rad));
            }

            // Close the path back to center, completing the pie slice
            path.Close();

            canvas.FillColor = color;
            canvas.FillPath(path);
        }
    }
}
