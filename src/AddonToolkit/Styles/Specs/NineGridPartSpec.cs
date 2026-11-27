using System.Numerics;

namespace AddonToolkit.Styles.Specs;

/// <summary>描述多图九宫格中的单个切片项。</summary>
public readonly record struct NineGridPartSpec
(
    string  TexturePath,
    Vector2 Coordinates,
    Vector2 Size
);
