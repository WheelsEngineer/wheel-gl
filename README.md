# WheelGL — 用純 C# 從零手刻 3D 渲染引擎

> 「輪子好不好用不重要，自己造的才爽！我是輪子工程師。」

本專案是 YouTube 頻道 **「輪子工程師（WheelsEngineer）」** 教學系列 **`WheelGL`** 的完整原始碼，**依課程分目錄**，每一集皆為可獨立建置、獨立執行的 C# 專案。

- **零 3D 函式庫**：不呼叫 OpenGL / DirectX / Vulkan / Unity / Godot，所有像素操作、向量、矩陣、Rasterization、深度緩衝、Shader 皆由純 C# 手刻。
- **顯示外殼**：僅以跨平台 `SDL3-CS` 封裝於極簡 `Platform/SdlPlatform.cs`，負責開原生視窗與每個 Frame 把 `uint[]` 像素陣列貼上螢幕。

---

## 課程目錄

| 目錄 | 集數主題 | 核心內容 |
| :--- | :--- | :--- |
| [`EP01_FrameBufferAndLine/`](./EP01_FrameBufferAndLine) | **EP.01** 螢幕其實是一條陣列 | 一維連續 `FrameBuffer`、32 位元色彩轉換、Bresenham 純整數畫線、旋轉 3D 線框立方體 |

---

## 快速執行

需求：.NET SDK（支援 `.NET 7+`；跨平台支援 Windows / macOS Apple Silicon / Linux）

```bash
cd EP01_FrameBufferAndLine
dotnet run
```

也可以直接用 Visual Studio / JetBrains Rider / VS Code 開啟根目錄的 [`WheelGL.sln`](./WheelGL.sln)。
