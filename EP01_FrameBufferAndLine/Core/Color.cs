namespace WheelGL.Core;

/// <summary>
/// 內部渲染管線使用的線性浮點顏色結構（範圍 0.0f ~ 1.0f，方便光照相乘與混色），
/// 輸出到 FrameBuffer 時透過位元運算壓縮為 32-bit RGBA8888 整數。
/// </summary>
public readonly record struct Color(float Red, float Green, float Blue, float Alpha = 1f)
{
    public static readonly Color Black = new(0.043f, 0.059f, 0.098f, 1f);
    public static readonly Color White = new(1f, 1f, 1f, 1f);
    public static readonly Color Cyan = new(0.22f, 0.74f, 0.97f, 1f);
    public static readonly Color Crimson = new(0.98f, 0.44f, 0.52f, 1f);
    public static readonly Color Violet = new(0.65f, 0.55f, 0.98f, 1f);

    /// <summary>
    /// 將 4 個浮點數（16 Bytes）透過位元運算轉成 32 位元整數顏色（4 Bytes，格式 0xRRGGBBAA）。
    /// </summary>
    public uint ToRgba32()
    {
        uint red = (uint)(Math.Clamp(Red, 0f, 1f) * 255f + 0.5f);
        uint green = (uint)(Math.Clamp(Green, 0f, 1f) * 255f + 0.5f);
        uint blue = (uint)(Math.Clamp(Blue, 0f, 1f) * 255f + 0.5f);
        uint alpha = (uint)(Math.Clamp(Alpha, 0f, 1f) * 255f + 0.5f);

        return (red << 24) | (green << 16) | (blue << 8) | alpha;
    }
}
