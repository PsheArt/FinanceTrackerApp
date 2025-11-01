using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Graphics;
using System.Diagnostics;
using ExpenseTrackerApp.Models;

namespace ExpenseTrackerApp.Helpers
{
    public class BarChartDrawable : IDrawable
    {
        public List<ChartDataPoint> Data { get; set; } = new();
        public Color BarColor { get; set; } = Colors.Orange;
        public Color TextColor { get; set; } = Colors.Black;
        public Color BackgroundColor { get; set; } = Colors.Transparent;

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (Data == null || Data.Count == 0) return;

            canvas.FillColor = BackgroundColor;
            canvas.FillRectangle(dirtyRect);

            float padding = dirtyRect.Width * 0.05f; 
            float barWidth = dirtyRect.Width * 0.15f; 
            float barSpacing = dirtyRect.Width * 0.08f; 

            float chartHeight = dirtyRect.Height * 0.7f;
            float startY = dirtyRect.Y + dirtyRect.Height - (dirtyRect.Height * 0.15f); 
            float startX = dirtyRect.X + padding;

            float fontSize = 14;
            if (Data.Count > 5)
            {
                fontSize = 12;
                barWidth = 35;
                barSpacing = 20;
            }
            float requiredWidth = padding * 2 + Data.Count * (barWidth + barSpacing);

            if (chartHeight <= 0) return;

            var maxValue = Data.Max(d => d.Value);
            if (maxValue <= 0) maxValue = 1;

            // === Горизонтальная сетка ===
            canvas.StrokeColor = TextColor.WithAlpha(0.2f);
            canvas.StrokeSize = 1;
            int gridLines = 5;
            for (int i = 1; i <= gridLines; i++)
            {
                float y = startY - i * (chartHeight / gridLines);
                canvas.DrawLine(dirtyRect.X + padding, y, dirtyRect.Right - padding, y);
            }

            // === Линия среднего значения ===
            var avg = Data.Average(d => d.Value);
            float avgY = startY - (float)(avg / maxValue * chartHeight);
            canvas.StrokeColor = Colors.Blue.WithAlpha(0.7f);
            canvas.StrokeSize = 2;
            canvas.DrawLine(dirtyRect.X + padding, avgY, dirtyRect.Right - padding, avgY);

            // Подпись "Среднее" — ближе к последнему столбцу
            string avgLabel = $"Среднее: {avg:F0}";

            canvas.FontSize = fontSize;
            canvas.FontColor = Colors.Blue;
            var avgBounds = MeasureText(avgLabel, fontSize);

            float lastBarX = startX + (Data.Count - 1) * (barWidth + barSpacing);
            float avgX = lastBarX + barWidth + 10;
            float avgYText = avgY - 5;

            if (avgX + avgBounds.Width > dirtyRect.Right - padding)
            {
                avgX = dirtyRect.Right - padding - avgBounds.Width - 5;
            }

            canvas.DrawString(avgLabel, avgX, avgYText, HorizontalAlignment.Left);

            // === Столбцы и подписи ===
            canvas.FontSize = fontSize;


            canvas.FontSize = fontSize;
            // Определяем цвета по теме
            Color valueBackgroundColor = Application.Current?.RequestedTheme == AppTheme.Dark
                ? Colors.Gray : Colors.White;
            Color valueTextColor = Application.Current?.RequestedTheme == AppTheme.Dark
                ? Colors.White : Colors.Black;
            Color periodTextColor = Application.Current?.RequestedTheme == AppTheme.Dark
                ? Colors.LightGray : Colors.Black;

            for (int i = 0; i < Data.Count; i++)
            {
                var point = Data[i];
                float x = startX + i * (barWidth + barSpacing);
                float barHeight = (float)(point.Value / maxValue * chartHeight);
                float y = startY - barHeight;

                // Столбец
                canvas.FillColor = BarColor;
                canvas.FillRectangle(x, y, barWidth, barHeight);

                // Значение над столбцом
                string valueLabel = $"{point.Value:F0}";
                var valueBounds = MeasureText(valueLabel, fontSize);
                float valueX = x + barWidth / 2 - valueBounds.Width / 2;
                float valueY = y - 25;

                // Фон под значением — теперь зависит от темы
                canvas.FillColor = valueBackgroundColor;
                canvas.FillRectangle(valueX - 4, valueY - 4, valueBounds.Width + 8, valueBounds.Height + 8);
                canvas.FontColor = valueTextColor;
                canvas.DrawString(valueLabel, valueX, valueY, HorizontalAlignment.Center);

                // Подпись периода
                string period = ShortenPeriod(point.Period);
                var periodBounds = MeasureText(period, fontSize);
                float periodX = x + barWidth / 2 - periodBounds.Width / 2;
                float periodY = startY + 10;
                canvas.FontColor = periodTextColor;
                canvas.DrawString(period, periodX, periodY, HorizontalAlignment.Center);
            }
        }

        private SizeF MeasureText(string text, float fontSize)
        {
            float width = Math.Max(1, text.Length * 7.5f);
            float height = fontSize * 1.3f;
            return new SizeF(width, height);
        }

        private string ShortenPeriod(string period)
        {
            if (string.IsNullOrWhiteSpace(period)) return "";

            // "May 2025" → "Май"
            if (period.Contains(" "))
            {
                var parts = period.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0)
                {
                    return parts[0] switch
                    {
                        "Jan" => "Янв",
                        "Feb" => "Фев",
                        "Mar" => "Мар",
                        "Apr" => "Апр",
                        "May" => "Май",
                        "Jun" => "Июн",
                        "Jul" => "Июл",
                        "Aug" => "Авг",
                        "Sep" => "Сен",
                        "Oct" => "Окт",
                        "Nov" => "Ноя",
                        "Dec" => "Дек",
                        _ => parts[0].Length > 3 ? parts[0].Substring(0, 3) : parts[0]
                    };
                }
            }

            // "2025-05" → "Май"
            if (period.Length >= 7 && period[4] == '-')
            {
                var monthNum = period.Substring(5, 2);
                return monthNum switch
                {
                    "01" => "Янв",
                    "02" => "Фев",
                    "03" => "Мар",
                    "04" => "Апр",
                    "05" => "Май",
                    "06" => "Июн",
                    "07" => "Июл",
                    "08" => "Авг",
                    "09" => "Сен",
                    "10" => "Окт",
                    "11" => "Ноя",
                    "12" => "Дек",
                    _ => period.Substring(0, Math.Min(3, period.Length))
                };
            }

            return period.Length > 6 ? period.Substring(0, 6) : period;
        }
    }
}
