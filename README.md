# AddonToolkit

游戏原生界面组件的 C# 封装，由 AtmoOmen 独立维护。

本项目源自 [KamiToolKit](https://github.com/MidoriKami/KamiToolKit) 的 MIT 许可版本，项目结构、接口和实现已独立演进。

本项目依赖 [OmenTools](https://github.com/AtmoOmen/OmenTools) 及其依赖的 [FFXIVClientStructs.Expansion](https://github.com/AtmoOmen/FFXIVClientStructs.Expansion)，三个项目应置于同一级目录。

## 生命周期

先调用 `DService.InitAsync(pluginInterface)`，再调用 `AddonToolkitLibrary.InitAsync(cancellationToken)`。

卸载时，先释放业务界面，再等待 `AddonToolkitLibrary.DisposeAsync()` 完成，最后调用 `DService.UninitAsync()`。

Dalamud 服务、调试命令与调试窗口由 OmenTools 提供，原生界面与节点资源由 AddonToolkit 管理。

## 界面风格

`AddonToolkit.Styles` 为所有窗口与基础控件提供内建的级联风格体系。`UIStyle` 负责窗口分层外观、度量、语义文字色板及全部基础控件的视觉规格，业务模块只需声明控件与布局，无需手动指定资源坐标或为各主题维护配色。

### 内置风格（`UIStyles`）

- `UIStyles.Standard`：游戏标准系统风格，随全局暗黑、明亮、经典、清蓝主题自动联动。
- `UIStyles.Island`：无人岛（MJI）木纹风格，包含完整专属按钮、页签、下拉框、滚动条、列表项、输入框、子面板与深棕文字色板。
- `UIStyles.OccultCrescent`：新月岛（MKD）星空风格，包含裁剪月亮与纹饰窗框、焦点时间轴及面板，交互控件自动回退标准皮肤。
- `UIStyles.BeastmasterNote` / `UIStyles.BeastmasterShop`：驯兽师（XBM）图鉴与商店双风格，使用九图独立拼接九宫格与暖色描边色板。
- `UIStyles.CosmicExploration`：宇宙探索（WKS）科幻风格，包含顶层金属边框、网格底纹、专属按钮、下拉框、滚动条与高对比色板。
- `UIStyles.BlueMage`：青魔法书（Aoz）典籍风格，包含蓝边羊皮纸外框、圆形饰框关闭按钮与典籍面板。

### 窗口与附加面板

在 `NativeAddon` 或 `AttachedAddon` 初始化时直接指定 `Style`，风格会自动级联至窗口外框与整棵节点子树：

```csharp
var addon = new ExampleAddon
{
    InternalName = "ExampleIslandWindow",
    Title        = title,
    Size         = new(480, 384),
    Style        = UIStyles.Island
};
```

附加面板默认隐藏标题栏（`ShowWindowHeader = false`），沿用同一套 `WindowNode` 与 `UIStyle` 体系；游离挂接到原生界面的独立节点也可直接设置 `node.Style = UIStyles.Island`。

### 风格感知控件

- `TextNode`：默认采用 `UITextRole.Body`，可通过 `Role` 指定 `Title`、`Subtitle`、`Heading`、`Body`、`Secondary`、`Accent`、`Button`、`PrimaryButton`、`Input`、`Placeholder`；用户显式覆写的字号、颜色或标记受保护，不会被级联覆盖。
- `ButtonNode`、`CheckboxNode`、`RadioButtonNode`、`DropDownNode<T>`、`TextInputNode`、`NumericInputNode`、`ScrollBarNode`、`ListItemNode<T>`、`CollapsingHeaderNode`：挂载至带风格的容器或窗口后自动切换对应皮肤。
- `SeparatorNode`：支持 `Solid`、`Dashed`、`Header`、`Vertical` 四种语义分隔线。
- `LayoutNode.Surface`：为布局容器绑定随当前风格联动的语义底板（`Panel`、`Inset`、`Card`、`Highlight`、`HeaderBar`）。

### 扩展自定义风格

继承 `UIStyle`，仅需实现 `WindowMetrics` 与 `CreateWindowChrome()`，并按需覆写差异控件规格，未覆写部分自动沿用标准皮肤与全局主题联动能力。

## 许可证

MIT，详见 [LICENSE](LICENSE) 与扩展组件的 [LICENSE.Extensions](LICENSE.Extensions)。
