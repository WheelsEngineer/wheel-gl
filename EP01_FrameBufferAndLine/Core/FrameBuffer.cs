namespace WheelGL.Core;

/// <summary>
/// 一維連續記憶體畫布（index = y * Width + x），
/// 可透過 Pixels 直接將整塊像素資料交給顯示外殼貼上螢幕。
/// </summary>
public sealed class FrameBuffer : IFrameBuffer
{
    private readonly uint[] _pixels;

    public int Width { get; }
    public int Height { get; }
    public ReadOnlySpan<uint> Pixels => _pixels;

    public FrameBuffer(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), "FrameBuffer dimensions must be positive.");
        }

        Width = width;
        Height = height;
        _pixels = new uint[width * height];
    }

    public void Clear(Color color)
    {
        Array.Fill(_pixels, color.ToRgba32());
    }

    public void SetPixel(int x, int y, Color color)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            return;
        }

        _pixels[y * Width + x] = color.ToRgba32();
    }

    /// <summary>
    /// 1962 年 Bresenham 全象限純整數畫線演算法：
    /// 迴圈內零浮點數、零乘除法，只用整數加減追蹤理想直線誤差。
    /// </summary>
    public void DrawLine(int startX, int startY, int endX, int endY, Color color)
    {
        int deltaX = Math.Abs(endX - startX);
        int stepX = startX < endX ? 1 : -1;
        int deltaY = -Math.Abs(endY - startY);
        int stepY = startY < endY ? 1 : -1;
        int error = deltaX + deltaY;

        int currentX = startX;
        int currentY = startY;
        uint packedColor = color.ToRgba32();

        while (true)
        {
            if (currentX >= 0 && currentX < Width && currentY >= 0 && currentY < Height)
            {
                _pixels[currentY * Width + currentX] = packedColor;
            }

            if (currentX == endX && currentY == endY)
            {
                break;
            }

            int doubleError = error * 2;
            if (doubleError >= deltaY)
            {
                error += deltaY;
                currentX += stepX;
            }
            if (doubleError <= deltaX)
            {
                error += deltaX;
                currentY += stepY;
            }
        }
    }
}
