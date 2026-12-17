using System;

namespace Clay
{
    public sealed class Gaze
    {
        public double X { get; private set; }
        public double Y { get; private set; }
        public bool Right { get; private set; }

        public Gaze()
        {
            Right = false;
        }

        public void Step(double dx, double dy, double dt)
        {
            if (double.IsNaN(dt) || double.IsInfinity(dt) || dt <= 0.0)
                return;

            double tx = Clamp(dx / 160.0, -1.0, 1.0);
            double ty = Clamp(dy / 95.0, -1.0, 1.0);
            double a = 1.0 - Math.Exp(-dt / 0.09);

            X += (tx - X) * a;
            Y += (ty - Y) * a;

            if (X > 0.22)
                Right = true;
            else if (X < -0.22)
                Right = false;
        }

        private static double Clamp(double v, double min, double max)
        {
            if (double.IsNaN(v) || double.IsInfinity(v))
                return 0.0;

            if (v < min) return min;
            if (v > max) return max;
            return v;
        }
    }
}
