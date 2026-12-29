namespace WheelGL.Core;

/// <summary>
/// EP.01 極簡手刻 3D 向量（後續會擴充點積、外積、正規化與 4x4 矩陣運算）。
/// </summary>
public readonly record struct Vector3(float X, float Y, float Z)
{
    public Vector3 RotateY(float radians)
    {
        float cosine = MathF.Cos(radians);
        float sine = MathF.Sin(radians);
        return new Vector3(X * cosine + Z * sine, Y, -X * sine + Z * cosine);
    }

    public Vector3 RotateX(float radians)
    {
        float cosine = MathF.Cos(radians);
        float sine = MathF.Sin(radians);
        return new Vector3(X, Y * cosine - Z * sine, Y * sine + Z * cosine);
    }
}
