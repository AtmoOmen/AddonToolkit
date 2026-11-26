namespace AddonToolkit.Enums;

/// <summary>
///     节点自动填充父布局剩余空间的方向。
/// </summary>
[Flags]
public enum LayoutFill
{
    /// <summary>不自动填充。</summary>
    Disabled = 0,

    /// <summary>填充水平方向。</summary>
    Horizontal = 1,

    /// <summary>填充垂直方向。</summary>
    Vertical = 2,

    /// <summary>同时填充两个方向。</summary>
    Both = Horizontal | Vertical
}
