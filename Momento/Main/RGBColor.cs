namespace Momento.Main
{
    public struct RGBColor
    {
        public RGBColor(byte red, byte green, byte blue)
        {
            R = red;
            G = green;
            B = blue;
        }

        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }
    }
}
