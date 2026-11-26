using AddonToolkit.Enums;

namespace AddonToolkit.Interfaces;

/// <summary>
///     声明节点需要填充父布局剩余空间的方向。
/// </summary>
public interface ILayoutFiller
{
    /// <summary>
    ///     获取或设置自动填充的方向。
    /// </summary>
    LayoutFill LayoutFill { get; set; }
}
