namespace WheelGL.Core;

/// <summary>
/// 渲染核心與底層視窗系統解耦的畫布介面。
/// 無論底層是 SDL3 原生視窗、圖片輸出或終端機顯示，渲染核心程式碼都不需要修改。
/// </summary>
public interface IFrameBuffer
{
    int Width { get; }
    int Height { get; }
    ReadOnlySpan<uint> Pixels { get; }

    void Clear(Color color);
    void SetPixel(int x, int y, Color color);
    void DrawLine(int startX, int startY, int endX, int endY, Color color);
}
