using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clock.Drawables
{
    internal class ClockDrawable : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dReact)
        {
            var now = DateTime.Now;
            var clockCenterP = new PointF(200, 300);
            var clockpoint12 = new PointF(200, 210);
            var clockpoint6 = new PointF(200, 390);
            var clockpoint3 = new PointF(290, 300);
            var clockpoint9 = new PointF(110, 300);

            var circleRad = 100;

            canvas.StrokeColor = Colors.Black;
            canvas.StrokeSize = 6;

            canvas.DrawCircle(clockCenterP, circleRad); // рамка
            canvas.DrawCircle(clockCenterP, 6); // точка внутри
            canvas.DrawCircle(clockpoint12, 2); // точка на 12
            canvas.DrawCircle(clockpoint6, 2); // точка на 6
            canvas.DrawCircle(clockpoint3, 2); // точка на 3
            canvas.DrawCircle(clockpoint9, 2); // точка на 9

            canvas.StrokeSize = 4;

            var hourP = GetHourHand(now, circleRad, clockCenterP);
            canvas.DrawLine(clockCenterP, hourP);

            var minuteP = GetMinuteHand(now, circleRad, clockCenterP);
            canvas.DrawLine(clockCenterP, minuteP);

            canvas.StrokeSize = 2; // секундная стрелка должна быть тоньше
            var secP = GetSecHand(now, circleRad, clockCenterP);
            canvas.DrawLine(clockCenterP, secP);

            //вывод цифрового формата времени с датой
            canvas.FontColor = Colors.Black;
            canvas.FontSize = 50;
            canvas.DrawString(now.ToString("HH:mm:ss"), 200, 245, 500, 100, HorizontalAlignment.Center, VerticalAlignment.Top); 
            canvas.FontSize = 35;
            canvas.DrawString(now.ToString("D"), 215, 310, 500, 100, HorizontalAlignment.Center, VerticalAlignment.Top);
            canvas.SetShadow(new SizeF(2, 2), 4, Colors.Gray);
        }

        internal static PointF GetHourHand(DateTime curTime, int radius, PointF center)
        {

            int nowH = curTime.Hour;

            if (nowH > 12)
                nowH -= 12; // перевод времени на 12 часовой формат

            var angleDegrees = (nowH * 360) / 12;
            var angle = (Math.PI / 180.0) * angleDegrees;

            var hourShorter = radius * .8; // часовая стрелка должна быть короче
            PointF outerPoint = new((float)(hourShorter * Math.Sin(angle)) + center.X, (float)(-hourShorter * Math.Cos(angle)) + center.Y);

            return outerPoint;
        }

        internal static PointF GetMinuteHand(DateTime curTime, int radius, PointF center)
        {

            int nowM = curTime.Minute;

            var angleDegrees = (nowM * 360) / 60;
            var angle = (Math.PI / 180.0) * angleDegrees;

            PointF outerPoint = new((float)(radius * Math.Sin(angle)) + center.X, (float)(-radius * Math.Cos(angle)) + center.Y);

            return outerPoint;
        }

        internal static PointF GetSecHand(DateTime curTime, int radius, PointF center)
        {

            int currentSecond = curTime.Second;

            var angleDegrees = (currentSecond * 360) / 60;
            var angle = (Math.PI / 180.0) * angleDegrees;

            PointF outerPoint = new((float)(radius * Math.Sin(angle) + center.X), (float)(-radius * Math.Cos(angle)) + center.Y);

            return outerPoint;
        }
    }
}
