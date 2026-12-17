using System;

namespace Clay {
    public static class GazeTest {
        public static void Run() {
            const double dt = 1.0 / 60.0;
            double[] xs = { -160.0, 160.0 }, ys = { -95.0, 95.0 };
            foreach (double x in xs) foreach (double y in ys) {
                Gaze g = new Gaze();
                for (int i = 0; i < 60; i++) g.Step(x, y, dt);
                if (Math.Abs(g.X) < 0.9 || Math.Abs(g.Y) < 0.9 || (g.X > 0) != (x > 0) || (g.Y > 0) != (y > 0) || g.Right != (x > 0)) throw new Exception("四角失败");
                for (int i = 0; i < 60; i++) g.Step(0, 0, dt);
                if (Math.Abs(g.X) > 0.05 || Math.Abs(g.Y) > 0.05 || g.Right != (x > 0)) throw new Exception("回中失败");
            }
            Gaze h = new Gaze();
            for (int i = 0; i < 60; i++) h.Step(20, 0, dt);
            if (h.Right || h.X <= 0 || h.X >= 0.22) throw new Exception("轻微横移不翻身失败");
            for (int i = 0; i < 60; i++) h.Step(160, 0, dt);
            for (int i = 0; i < 60; i++) h.Step(-20, 0, dt);
            if (!h.Right || h.X >= 0 || h.X <= -0.22) throw new Exception("轻微横移不翻身失败");
            foreach (double y in ys) {
                Gaze v = new Gaze();
                for (int i = 0; i < 60; i++) v.Step(0, y, dt);
                if (Math.Abs(v.X) > 0.01 || (v.Y > 0) != (y > 0) || Math.Abs(v.Y) < 0.9 || v.Right) throw new Exception("纯垂直失败");
            }
        }
    }
}
