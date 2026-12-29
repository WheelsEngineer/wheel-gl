using System.Diagnostics;
using SDL3;
using WheelGL.Core;

namespace WheelGL.Platform;

/// <summary>
/// 極簡跨平台顯示器外殼（SDL3-CS）。
/// 嚴格遵守造輪子規則：只負責開原生視窗、讀取按鍵，並將我們手算好的 uint[] FrameBuffer 整塊貼上螢幕，
/// 絕不使用任何 SDL 內建繪圖或 3D API。
/// </summary>
public sealed class SdlPlatform
{
    public static void Run(string title, int width, int height, Action<IFrameBuffer, float, int> onRender, Action<int>? onKeyDown = null)
    {
        if (!SDL.Init(SDL.InitFlags.Video))
        {
            throw new InvalidOperationException($"SDL.Init failed: {SDL.GetError()}");
        }

        if (!SDL.CreateWindowAndRenderer(title, width, height, 0, out var window, out var renderer))
        {
            SDL.Quit();
            throw new InvalidOperationException($"CreateWindowAndRenderer failed: {SDL.GetError()}");
        }

        // 開啟 VSync（鎖定螢幕更新率，避免軟體渲染迴圈空轉吃滿 CPU）
        SDL.SetRenderVSync(renderer, 1);

        // RGBA8888 對應 Color.ToRgba32() 的 32 位元顏色格式：(red << 24) | (green << 16) | (blue << 8) | alpha
        var texture = SDL.CreateTexture(renderer, SDL.PixelFormat.RGBA8888, SDL.TextureAccess.Streaming, width, height);

        if (texture == IntPtr.Zero)
        {
            SDL.DestroyRenderer(renderer);
            SDL.DestroyWindow(window);
            SDL.Quit();
            throw new InvalidOperationException($"CreateTexture failed: {SDL.GetError()}");
        }

        var frameBuffer = new FrameBuffer(width, height);
        var stopwatch = Stopwatch.StartNew();
        int frameCount = 0;
        bool isRunning = true;

        try
        {
            while (isRunning)
            {
                while (SDL.PollEvent(out var sdlEvent))
                {
                    var eventType = (SDL.EventType)sdlEvent.Type;
                    if (eventType == SDL.EventType.Quit)
                    {
                        isRunning = false;
                    }
                    else if (eventType == SDL.EventType.KeyDown)
                    {
                        if (sdlEvent.Key.Key == SDL.Keycode.Escape)
                        {
                            isRunning = false;
                        }
                        else
                        {
                            onKeyDown?.Invoke((int)sdlEvent.Key.Key);
                        }
                    }
                }

                float elapsedSeconds = (float)stopwatch.Elapsed.TotalSeconds;
                onRender(frameBuffer, elapsedSeconds, frameCount++);

                // 零拷貝：直接固定一維 uint[] 位址並整塊送入 Streaming Texture
                unsafe
                {
                    fixed (uint* pixelPointer = frameBuffer.Pixels)
                    {
                        SDL.UpdateTexture(texture, IntPtr.Zero, (IntPtr)pixelPointer, width * sizeof(uint));
                    }
                }

                SDL.RenderTexture(renderer, texture, IntPtr.Zero, IntPtr.Zero);
                SDL.RenderPresent(renderer);
            }
        }
        finally
        {
            SDL.DestroyTexture(texture);
            SDL.DestroyRenderer(renderer);
            SDL.DestroyWindow(window);
            SDL.Quit();
        }
    }
}
