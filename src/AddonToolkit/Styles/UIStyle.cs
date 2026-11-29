using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Styles.Specs;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Styles;

/// <summary>定义一套完整的界面风格规格（窗口度量、分层外框、文字角色与全部基础控件皮肤）。风格对象无状态且可跨窗口复用。</summary>
public abstract class UIStyle
{
    /// <summary>窗口外框内边距、最小尺寸、标题栏与按钮槽位度量。</summary>
    public abstract WindowMetricsSpec WindowMetrics { get; }

    /// <summary>创建窗口底层与顶层装饰外观，由 WindowNode 统一管理生命周期与尺寸联动。</summary>
    public abstract WindowChrome CreateWindowChrome();

    /// <summary>窗口关闭按钮规格。</summary>
    public virtual CloseButtonStyleSpec CloseButton => STANDARD_CLOSE_BUTTON;

    /// <summary>窗口设置按钮切片。</summary>
    public virtual TextureSlice ConfigButton => STANDARD_CONFIG_BUTTON;

    /// <summary>窗口帮助按钮切片。</summary>
    public virtual TextureSlice HelpButton => STANDARD_HELP_BUTTON;

    /// <summary>窗口标题栏辅助图标按钮（设置/帮助）常态叠加亮度（0~255）。</summary>
    public virtual Vector3 HeaderIconButtonAddColor => Vector3.Zero;

    /// <summary>圆形图标（CircleButtons.tex）常态叠加色（-255~255）。</summary>
    public virtual Vector3 CircleIconAddColor => Vector3.Zero;

    /// <summary>复选框皮肤规格。</summary>
    public virtual CheckBoxStyleSpec CheckBox => STANDARD_CHECKBOX;

    /// <summary>单选框与页签皮肤规格。</summary>
    public virtual RadioButtonStyleSpec RadioButton => STANDARD_RADIO_BUTTON;

    /// <summary>下拉框皮肤规格。</summary>
    public virtual DropDownStyleSpec DropDown => STANDARD_DROP_DOWN;

    /// <summary>文本输入框皮肤规格。</summary>
    public virtual TextInputStyleSpec TextInput => STANDARD_TEXT_INPUT;

    /// <summary>数值输入框皮肤规格。</summary>
    public virtual NumericInputStyleSpec NumericInput => STANDARD_NUMERIC_INPUT;

    /// <summary>滚动条皮肤规格。</summary>
    public virtual ScrollBarStyleSpec ScrollBar => STANDARD_SCROLL_BAR;

    /// <summary>列表项悬停与选中皮肤规格。</summary>
    public virtual ListItemStyleSpec ListItem => STANDARD_LIST_ITEM;

    /// <summary>可折叠标题栏皮肤规格。</summary>
    public virtual CollapsingHeaderStyleSpec CollapsingHeader => STANDARD_COLLAPSING_HEADER;

    /// <summary>按文字语义用途获取字体、字号、行距、配色与文字标记。</summary>
    public virtual TextStyleSpec GetTextStyle(UITextRole role) =>
        role switch
        {
            UITextRole.Title         => STANDARD_TITLE_TEXT,
            UITextRole.Subtitle      => STANDARD_SUBTITLE_TEXT,
            UITextRole.Heading       => STANDARD_HEADING_TEXT,
            UITextRole.Secondary     => STANDARD_SECONDARY_TEXT,
            UITextRole.Accent        => STANDARD_ACCENT_TEXT,
            UITextRole.Button        => STANDARD_BUTTON_TEXT,
            UITextRole.PrimaryButton => STANDARD_PRIMARY_BUTTON_TEXT,
            UITextRole.Input         => STANDARD_INPUT_TEXT,
            UITextRole.Placeholder   => STANDARD_PLACEHOLDER_TEXT,
            _                        => STANDARD_BODY_TEXT
        };

    /// <summary>按按钮变体获取对应皮肤规格。</summary>
    public virtual ButtonStyleSpec GetButtonSpec(ButtonStyle style) =>
        style switch
        {
            ButtonStyle.ButtonB   => STANDARD_BUTTON_B,
            ButtonStyle.IconFrame => STANDARD_BUTTON_ICON_FRAME,
            ButtonStyle.ListItem  => STANDARD_BUTTON_LIST_ITEM,
            _                     => STANDARD_BUTTON_A
        };

    /// <summary>按分隔线类型获取对应皮肤规格。</summary>
    public virtual SeparatorStyleSpec GetSeparatorSpec(SeparatorKind kind) =>
        kind switch
        {
            SeparatorKind.Dashed   => STANDARD_SEPARATOR_DASHED,
            SeparatorKind.Vertical => STANDARD_SEPARATOR_VERTICAL,
            _                      => STANDARD_SEPARATOR_SOLID
        };

    /// <summary>按容器底板语义获取九宫格规格。</summary>
    public virtual NineGridSpec GetSurfaceSpec(SurfaceKind kind) =>
        kind switch
        {
            SurfaceKind.Inset     => STANDARD_SURFACE_INSET,
            SurfaceKind.Card      => STANDARD_SURFACE_CARD,
            SurfaceKind.Highlight => STANDARD_SURFACE_HIGHLIGHT,
            SurfaceKind.HeaderBar => STANDARD_SURFACE_HEADER_BAR,
            _                     => STANDARD_SURFACE_PANEL
        };

    #region 常量

    private const string WINDOW_BUTTON_TEXTURE   = "ui/uld/WindowA_Button.tex";
    private const string WINDOW_LINE_TEXTURE     = "ui/uld/WindowA_Line.tex";
    private const string DASHED_LINE_TEXTURE     = "ui/uld/Lines.tex";
    private const string BUTTON_A_TEXTURE        = "ui/uld/ButtonA.tex";
    private const string BUTTON_B_TEXTURE        = "ui/uld/ButtonB.tex";
    private const string BG_PARTS_TEXTURE        = "ui/uld/BgParts.tex";
    private const string CHECKBOX_A_TEXTURE      = "ui/uld/CheckBoxA.tex";
    private const string RADIO_BUTTON_A_TEXTURE  = "ui/uld/RadioButtonA.tex";
    private const string TAB_BUTTON_A_TEXTURE    = "ui/uld/TabButtonA.tex";
    private const string DROP_DOWN_A_TEXTURE     = "ui/uld/DropDownA.tex";
    private const string LIST_B_TEXTURE          = "ui/uld/ListB.tex";
    private const string TEXT_INPUT_A_TEXTURE    = "ui/uld/TextInputA.tex";
    private const string NUMERIC_STEPPER_TEXTURE = "ui/uld/NumericStepperB.tex";
    private const string SCROLL_BAR_A_TEXTURE    = "ui/uld/ScrollBarA.tex";
    private const string LIST_ITEM_A_TEXTURE     = "ui/uld/ListItemA.tex";
    private const string LIST_ITEM_B_TEXTURE     = "ui/uld/ListItemB.tex";

    private static readonly TextStyleSpec STANDARD_TITLE_TEXT = new
    (
        FontType.Axis,
        14,
        14,
        2,
        7,
        TextFlags.AutoAdjustNodeSize
    );

    private static readonly TextStyleSpec STANDARD_SUBTITLE_TEXT = new
    (
        FontType.Axis,
        12,
        12,
        3,
        6
    );

    private static readonly TextStyleSpec STANDARD_HEADING_TEXT = new
    (
        FontType.Axis,
        14,
        24,
        2,
        7,
        UseThemeEmboss: true
    );

    private static readonly TextStyleSpec STANDARD_BODY_TEXT = new
    (
        FontType.Axis,
        14,
        20,
        8,
        7,
        UseThemeEmboss: true
    );

    private static readonly TextStyleSpec STANDARD_SECONDARY_TEXT = new
    (
        FontType.Axis,
        12,
        18,
        3,
        7,
        UseThemeEmboss: true
    );

    private static readonly TextStyleSpec STANDARD_ACCENT_TEXT = new
    (
        FontType.Axis,
        14,
        20,
        2,
        7,
        UseThemeEmboss: true
    );

    private static readonly TextStyleSpec STANDARD_BUTTON_TEXT = new
    (
        FontType.Axis,
        12,
        20,
        50,
        7
    );

    private static readonly TextStyleSpec STANDARD_PRIMARY_BUTTON_TEXT = new
    (
        FontType.Axis,
        14,
        20,
        50,
        54,
        TextFlags.Edge
    );

    private static readonly TextStyleSpec STANDARD_INPUT_TEXT = new
    (
        FontType.Axis,
        12,
        14,
        1,
        7
    );

    private static readonly TextStyleSpec STANDARD_PLACEHOLDER_TEXT = new
    (
        FontType.Axis,
        12,
        14,
        3,
        7
    );

    private static readonly CloseButtonStyleSpec STANDARD_CLOSE_BUTTON = new
    (
        new Vector2(28.0f, 28.0f),
        new TextureSlice(WINDOW_BUTTON_TEXTURE, Vector2.Zero, new Vector2(28.0f, 28.0f)),
        Vector2.Zero
    );

    private static readonly TextureSlice STANDARD_CONFIG_BUTTON = new
    (
        WINDOW_BUTTON_TEXTURE,
        new Vector2(44.0f, 0.0f),
        new Vector2(16.0f, 16.0f)
    );

    private static readonly TextureSlice STANDARD_HELP_BUTTON = new
    (
        WINDOW_BUTTON_TEXTURE,
        new Vector2(28.0f, 0.0f),
        new Vector2(16.0f, 16.0f)
    );

    private static readonly ButtonStyleSpec STANDARD_BUTTON_A = new
    (
        NineGridSpec.Single(BUTTON_A_TEXTURE, Vector2.Zero, new Vector2(100.0f, 28.0f), new Vector4(0.0f, 0.0f, 16.0f, 16.0f)),
        new Vector2(100.0f, 28.0f),
        new Vector2(16.0f,  4.0f),
        new Vector2(16.0f,  3.0f),
        UITextRole.Button
    );

    private static readonly ButtonStyleSpec STANDARD_BUTTON_B = new
    (
        NineGridSpec.Single(BUTTON_B_TEXTURE, Vector2.Zero, new Vector2(80.0f, 36.0f), new Vector4(0.0f, 0.0f, 20.0f, 20.0f)),
        new Vector2(100.0f, 36.0f),
        new Vector2(16.0f,  6.0f),
        new Vector2(16.0f,  6.0f),
        UITextRole.PrimaryButton
    );

    private static readonly ButtonStyleSpec STANDARD_BUTTON_ICON_FRAME = new
    (
        NineGridSpec.Single(BG_PARTS_TEXTURE, new Vector2(33.0f, 65.0f), new Vector2(32.0f, 32.0f), new Vector4(8.0f)),
        new Vector2(40.0f, 40.0f),
        new Vector2(8.0f,  8.0f),
        new Vector2(8.0f,  8.0f),
        UITextRole.Button
    );

    private static readonly ButtonStyleSpec STANDARD_BUTTON_LIST_ITEM = new
    (
        NineGridSpec.Single(LIST_ITEM_A_TEXTURE, new Vector2(0.0f, 22.0f), new Vector2(64.0f, 22.0f), new Vector4(0.0f, 0.0f, 16.0f, 1.0f)),
        new Vector2(160.0f, 22.0f),
        new Vector2(10.0f,  1.0f),
        new Vector2(10.0f,  1.0f),
        UITextRole.Body
    );

    private static readonly CheckBoxStyleSpec STANDARD_CHECKBOX = new
    (
        new TextureSlice(CHECKBOX_A_TEXTURE, Vector2.Zero, new Vector2(16.0f, 16.0f)),
        new TextureSlice(CHECKBOX_A_TEXTURE, new Vector2(16.0f,               0.0f), new Vector2(16.0f, 16.0f)),
        16.0f,
        UITextRole.Body
    );

    private static readonly RadioButtonStyleSpec STANDARD_RADIO_BUTTON = new
    (
        new TextureSlice(RADIO_BUTTON_A_TEXTURE, Vector2.Zero, new Vector2(16.0f,  16.0f), WrapMode.Tile),
        new TextureSlice(RADIO_BUTTON_A_TEXTURE, new Vector2(16.0f,                0.0f),  new Vector2(16.0f, 16.0f), WrapMode.Tile),
        NineGridSpec.Single(TAB_BUTTON_A_TEXTURE, Vector2.Zero, new Vector2(88.0f, 26.0f), new Vector4(0.0f,                            0.0f, 16.0f, 16.0f)),
        NineGridSpec.Single(TAB_BUTTON_A_TEXTURE, new Vector2(0.0f,                26.0f), new Vector2(88.0f, 26.0f), new Vector4(0.0f, 0.0f, 16.0f, 16.0f)),
        new Vector2(88.0f, 26.0f),
        UITextRole.Body,
        UITextRole.Button
    );

    private static readonly DropDownStyleSpec STANDARD_DROP_DOWN = new
    (
        NineGridSpec.Single(DROP_DOWN_A_TEXTURE, Vector2.Zero, new Vector2(44.0f, 23.0f), new Vector4(0.0f, 0.0f, 16.0f, 16.0f)),
        new TextureSlice(DROP_DOWN_A_TEXTURE, new Vector2(44.0f,                  0.0f), new Vector2(12.0f, 12.0f)),
        NineGridSpec.Single(LIST_B_TEXTURE, Vector2.Zero, new Vector2(32.0f,      32.0f), new Vector4(10.0f, 12.0f, 10.0f, 10.0f)),
        23.0f,
        UITextRole.Button
    );

    private static readonly TextInputStyleSpec STANDARD_TEXT_INPUT = new
    (
        NineGridSpec.Single(TEXT_INPUT_A_TEXTURE, new Vector2(24.0f, 0.0f), new Vector2(24.0f, 24.0f), new Vector4(10.0f)),
        NineGridSpec.Single(TEXT_INPUT_A_TEXTURE, Vector2.Zero,             new Vector2(24.0f, 24.0f), new Vector4(10.0f)),
        new TextureSlice(TEXT_INPUT_A_TEXTURE, new Vector2(68.0f, 0.0f), new Vector2(4.0f, 24.0f)),
        NineGridSpec.Single(TEXT_INPUT_A_TEXTURE, new Vector2(48.0f, 0.0f), new Vector2(20.0f, 20.0f), new Vector4(8.0f, 8.0f, 9.0f, 9.0f), 4),
        UITextRole.Input,
        UITextRole.Placeholder,
        67
    );

    private static readonly NumericInputStyleSpec STANDARD_NUMERIC_INPUT = new
    (
        NineGridSpec.Single(NUMERIC_STEPPER_TEXTURE, new Vector2(56.0f, 0.0f), new Vector2(24.0f, 24.0f), new Vector4(10.0f)),
        NineGridSpec.Single(TEXT_INPUT_A_TEXTURE,    Vector2.Zero,             new Vector2(24.0f, 24.0f), new Vector4(10.0f)),
        new TextureSlice(TEXT_INPUT_A_TEXTURE,    new Vector2(68.0f,                              0.0f), new Vector2(4.0f,  24.0f)),
        new TextureSlice(NUMERIC_STEPPER_TEXTURE, new Vector2(28.0f,                              0.0f), new Vector2(28.0f, 28.0f)),
        new TextureSlice(NUMERIC_STEPPER_TEXTURE, Vector2.Zero,                                          new Vector2(28.0f, 28.0f)),
        UITextRole.Input,
        67
    );

    private static readonly ScrollBarStyleSpec STANDARD_SCROLL_BAR = new
    (
        NineGridSpec.Single(SCROLL_BAR_A_TEXTURE, Vector2.Zero, new Vector2(8.0f, 16.0f), new Vector4(4.0f, 4.0f, 0.0f, 0.0f)),
        8.0f
    );

    private static readonly ListItemStyleSpec STANDARD_LIST_ITEM = new
    (
        NineGridSpec.Single(LIST_ITEM_A_TEXTURE, new Vector2(0.0f, 22.0f), new Vector2(64.0f, 22.0f), new Vector4(6.0f, 6.0f, 16.0f, 1.0f)),
        NineGridSpec.Single(LIST_ITEM_A_TEXTURE, Vector2.Zero,             new Vector2(64.0f, 22.0f), new Vector4(6.0f, 6.0f, 16.0f, 1.0f)),
        22.0f,
        UITextRole.Body
    );

    private static readonly CollapsingHeaderStyleSpec STANDARD_COLLAPSING_HEADER = new
    (
        NineGridSpec.Single(LIST_ITEM_B_TEXTURE, new Vector2(0.0f, 24.0f), new Vector2(48.0f, 28.0f), new Vector4(10.0f, 12.0f, 12.0f, 12.0f)),
        new TextureSlice(LIST_ITEM_B_TEXTURE, new Vector2(24.0f,   0.0f), new Vector2(24.0f,  24.0f)),
        new TextureSlice(LIST_ITEM_B_TEXTURE, Vector2.Zero,               new Vector2(24.0f,  24.0f)),
        28.0f,
        UITextRole.Button
    );

    private static readonly SeparatorStyleSpec STANDARD_SEPARATOR_SOLID = SeparatorStyleSpec.FromNineGrid
    (
        NineGridSpec.Single(WINDOW_LINE_TEXTURE, Vector2.Zero, new Vector2(32.0f, 4.0f), new Vector4(0.0f, 0.0f, 12.0f, 12.0f)),
        4.0f
    );

    private static readonly SeparatorStyleSpec STANDARD_SEPARATOR_DASHED = SeparatorStyleSpec.FromTile
    (
        new TextureSlice(DASHED_LINE_TEXTURE, new Vector2(0.0f, 7.0f), new Vector2(24.0f, 8.0f), WrapMode.Tile),
        8.0f
    );

    private static readonly SeparatorStyleSpec STANDARD_SEPARATOR_VERTICAL = SeparatorStyleSpec.FromNineGrid
    (
        NineGridSpec.Single(WINDOW_LINE_TEXTURE, Vector2.Zero, new Vector2(32.0f, 4.0f), new Vector4(0.0f, 0.0f, 12.0f, 12.0f)),
        4.0f,
        true
    );

    private static readonly NineGridSpec STANDARD_SURFACE_PANEL = NineGridSpec.Single
    (
        BG_PARTS_TEXTURE,
        new Vector2(1.0f,  1.0f),
        new Vector2(32.0f, 32.0f),
        new Vector4(8.0f)
    );

    private static readonly NineGridSpec STANDARD_SURFACE_INSET = NineGridSpec.Single
    (
        BG_PARTS_TEXTURE,
        new Vector2(33.0f, 1.0f),
        new Vector2(36.0f, 36.0f),
        new Vector4(9.0f)
    );

    private static readonly NineGridSpec STANDARD_SURFACE_CARD = NineGridSpec.Single
    (
        BG_PARTS_TEXTURE,
        new Vector2(141.0f, 1.0f),
        new Vector2(36.0f,  36.0f),
        new Vector4(9.0f)
    );

    private static readonly NineGridSpec STANDARD_SURFACE_HIGHLIGHT = NineGridSpec.Single
    (
        BG_PARTS_TEXTURE,
        new Vector2(69.0f, 1.0f),
        new Vector2(36.0f, 36.0f),
        new Vector4(9.0f)
    );

    private static readonly NineGridSpec STANDARD_SURFACE_HEADER_BAR = NineGridSpec.Single
    (
        BG_PARTS_TEXTURE,
        new Vector2(1.0f,  33.0f),
        new Vector2(32.0f, 32.0f),
        new Vector4(8.0f)
    );

    #endregion
}
