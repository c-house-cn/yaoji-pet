using System;
using System.Drawing;
namespace Studio {
internal static class SpriteCheck {
public static void Check(Bitmap b) {
    if (b == null) throw new ArgumentNullException("b");
    int w = b.Width, h = b.Height; long n = 0;
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) {
        int a = b.GetPixel(x, y).A;
        if ((x < 2 || y < 2 || x >= w - 2 || y >= h - 2) && a != 0) throw new ArgumentException();
        if (a != 0) n++;
    }
    if (b.GetPixel(w / 2, h / 2).A <= 200) throw new ArgumentException();
    if (n * 100 < (long)w * h * 25 || n * 100 > (long)w * h * 68) throw new ArgumentException();
}
}
}
