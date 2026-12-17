using System;

namespace Studio
{
    internal static class EarthForm
    {
        public static double Radius(double x, double y, double z, int seed)
        {
            int s = seed % 12;
            if (s < 0) s += 12;

            double sum = 0.0;
            for (int i = 0; i < 4; i++)
            {
                double t = 0.37 + 0.61 * s + i * 1.73 + 0.09 * i * s;
                double p = 1.13 + 1.27 * s + i * 2.29 + 0.17 * i * s;
                double dx = Math.Sin(t) * Math.Cos(p);
                double dy = Math.Sin(t) * Math.Sin(p);
                double dz = Math.Cos(t);
                double d = x * dx + y * dy + z * dz;
                double k = 1.15 + 0.48 * i;
                double ph = 0.70 + 0.83 * s + 1.41 * i;
                sum += (0.40 - 0.10 * i) * Math.Cos(k * d + ph);
            }

            sum = 1.25 * sum - 0.25 * sum * sum * sum;
            double r = 0.98 + 0.18 * sum;
            if (r < 0.80) return 0.80;
            if (r > 1.16) return 1.16;
            return r;
        }
    }
}
