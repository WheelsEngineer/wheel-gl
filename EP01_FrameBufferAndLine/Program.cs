using WheelGL.Core;
using WheelGL.Platform;

namespace WheelGL;

/// <summary>
/// WheelGL EP.01 實機展示程式：
/// 純手刻 FrameBuffer、32 位元色彩轉換與 Bresenham 畫線，畫出旋轉 3D 線框立方體
/// （刻意先丟掉 Z 軸做正交投影，為下一集的透視投影鋪路）。
/// 按 [Esc] 關閉視窗。
/// </summary>
internal static class Program
{
    private const int Width = 640;
    private const int Height = 480;

    private static readonly Vector3[] CubeVertices =
    {
        new(-1f, -1f, -1f), new(1f, -1f, -1f), new(1f, 1f, -1f), new(-1f, 1f, -1f),
        new(-1f, -1f,  1f), new(1f, -1f,  1f), new(1f, 1f,  1f), new(-1f, 1f,  1f),
    };

    private static readonly (int StartIndex, int EndIndex)[] CubeEdges =
    {
        (0, 1), (1, 2), (2, 3), (3, 0), // 背面四條邊
        (4, 5), (5, 6), (6, 7), (7, 4), // 正面四條邊
        (0, 4), (1, 5), (2, 6), (3, 7), // 前後連接邊
    };

    private static void Main()
    {
        Console.WriteLine("=== WheelGL EP.01 ===");
        Console.WriteLine("按 [Esc] 關閉視窗");

        SdlPlatform.Run("WheelGL EP.01 — FrameBuffer & Bresenham Line (640x480)", Width, Height, RenderWireframeCube);
    }

    private static void RenderWireframeCube(IFrameBuffer frameBuffer, float elapsedSeconds, int frameIndex)
    {
        frameBuffer.Clear(Color.Black);

        float angleY = elapsedSeconds * 1.0f;
        float angleX = 0.42f + MathF.Sin(elapsedSeconds * 0.6f) * 0.18f;
        float scale = 125f;

        static int ToScreenX(float x, float scaleFactor) => (int)MathF.Round(Width / 2f + x * scaleFactor);
        static int ToScreenY(float y, float scaleFactor) => (int)MathF.Round(Height / 2f - y * scaleFactor);

        foreach (var (startIndex, endIndex) in CubeEdges)
        {
            Vector3 startVertex = CubeVertices[startIndex].RotateY(angleY).RotateX(angleX);
            Vector3 endVertex = CubeVertices[endIndex].RotateY(angleY).RotateX(angleX);

            // 故意先直接丟掉 Z 軸（正交投影），感受「少了近大遠小」的效果
            Color edgeColor;
            if (startIndex >= 4 && endIndex >= 4)
            {
                edgeColor = Color.Cyan;
            }
            else if (startIndex < 4 && endIndex < 4)
            {
                edgeColor = Color.Crimson;
            }
            else
            {
                edgeColor = Color.Violet;
            }

            frameBuffer.DrawLine(ToScreenX(startVertex.X, scale), ToScreenY(startVertex.Y, scale), ToScreenX(endVertex.X, scale), ToScreenY(endVertex.Y, scale), edgeColor);
        }
    }
}
