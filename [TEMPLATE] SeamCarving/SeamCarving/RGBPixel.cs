using System;
using System.Runtime.InteropServices;

namespace SeamCarving
{
    [StructLayout(LayoutKind.Sequential)]
    public struct RGBPixel
    {
        public byte blue;
        public byte green;
        public byte red;

        public RGBPixel(byte r, byte g, byte b)
        {
            this.red = r;
            this.green = g;
            this.blue = b;
        }

        public override string ToString()
        {
            return string.Format("RGB({0},{1},{2})", red, green, blue);
        }
    }
}
