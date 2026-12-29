# EP.01｜螢幕其實是一條陣列：FrameBuffer、32 位元色彩轉換與 Bresenham 畫線

本目錄對應 **WheelGL EP.01** 完整可執行原始碼。

## 核心檔案導覽

- [`Core/IFrameBuffer.cs`](./Core/IFrameBuffer.cs)：渲染核心與視窗系統解耦介面
- [`Core/FrameBuffer.cs`](./Core/FrameBuffer.cs)：一維連續記憶體 `uint[]`、邊界檢查與 Bresenham 純整數畫線演算法
- [`Core/Color.cs`](./Core/Color.cs)：0~1 浮點色彩結構與 `ToRgba32()` 32 位元色彩轉換
- [`Core/Vector3.cs`](./Core/Vector3.cs)：手刻基礎 3D 向量與旋轉
- [`Platform/SdlPlatform.cs`](./Platform/SdlPlatform.cs)：極簡 `SDL3-CS` 顯示外殼（只開視窗＋`UpdateTexture` 貼像素）
- [`Program.cs`](./Program.cs)：EP.01 純手刻旋轉 3D 線框立方體展示

## 執行方式

```bash
dotnet run
```

按 **`Esc`** 關閉視窗。
