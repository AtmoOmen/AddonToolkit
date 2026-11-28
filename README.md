# AddonToolkit

高效、安全、现代化且完善的游戏原生界面组件的 C# 封装库，用于制作各种原生界面与组件，由 AtmoOmen 独立维护。

本项目源自 [KamiToolKit](https://github.com/MidoriKami/KamiToolKit) 的 MIT 许可版本，项目结构、接口和实现已独立演进。

本项目依赖 [OmenTools](https://github.com/AtmoOmen/OmenTools) 及其依赖的 [FFXIVClientStructs.Expansion](https://github.com/AtmoOmen/FFXIVClientStructs.Expansion)，三个项目应置于同一级目录。

## 生命周期

先调用 `DService.InitAsync(pluginInterface)`，再调用 `AddonToolkitLibrary.InitAsync(cancellationToken)`。

卸载时，先释放业务界面，再等待 `AddonToolkitLibrary.DisposeAsync()` 完成，最后调用 `DService.UninitAsync()`。

---

## 界面风格

`AddonToolkit.Styles` 为所有窗口与基础控件提供内建的级联风格体系。`UIStyle` 负责窗口分层外观、度量、语义文字色板及全部基础控件的视觉规格。

一个 Addon 只需要声明风格，其下的窗口、空间与布局即可自动套用风格，无需任何二次声明。

```csharp
var addon = new ExampleAddon
{
    InternalName = "ExampleIslandWindow",
    Title        = title,
    Size         = new(480, 384),
    Style        = UIStyles.Island
};
```

### 内置风格（`UIStyles`）

- `UIStyles.Standard`：游戏标准系统风格，跟随游戏颜色主题设置而变动。
- `UIStyles.Island`：无人岛风格。
- `UIStyles.OccultCrescent`：新月岛风格。
- `UIStyles.BeastmasterNote` / `UIStyles.BeastmasterShop`：驯兽师图鉴与商店双风格。
- `UIStyles.CosmicExploration`：宇宙探索风格。
- `UIStyles.BlueMage`：青魔法书风格。

### 扩展自定义风格

继承 `UIStyle`，仅需实现 `WindowMetrics` 与 `CreateWindowChrome()`，并按需覆写差异控件规格，未覆写部分自动沿用标准风格与全局主题联动能力。

---

## 许可证

MIT，详见 [LICENSE](LICENSE) 与扩展组件的 [LICENSE.Extensions](LICENSE.Extensions)。
