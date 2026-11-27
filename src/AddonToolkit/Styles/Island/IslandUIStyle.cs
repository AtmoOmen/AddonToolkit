using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Styles.Specs;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Styles.Island;

/// <summary>无人岛（MJI）完整界面风格，涵盖木纹外框、棕色按钮、页签、下拉框、列表项、滚动条、输入框、子面板与配套色板。</summary>
public sealed class IslandUIStyle : UIStyle
{
    public override WindowMetricsSpec WindowMetrics => METRICS;

    public override WindowChrome CreateWindowChrome() => new IslandWindowChrome();

    public override CloseButtonStyleSpec CloseButton => ISLAND_CLOSE_BUTTON;

    public override RadioButtonStyleSpec RadioButton => ISLAND_RADIO_BUTTON;

    public override DropDownStyleSpec DropDown => ISLAND_DROP_DOWN;

    public override TextInputStyleSpec TextInput => ISLAND_TEXT_INPUT;

    public override NumericInputStyleSpec NumericInput => ISLAND_NUMERIC_INPUT;

    public override ScrollBarStyleSpec ScrollBar => ISLAND_SCROLL_BAR;

    public override ListItemStyleSpec ListItem => ISLAND_LIST_ITEM;

    public override TextStyleSpec GetTextStyle(UITextRole role) =>
        role switch
        {
            UITextRole.Title         => ISLAND_TITLE_TEXT,
            UITextRole.Subtitle      => ISLAND_SUBTITLE_TEXT,
            UITextRole.Heading       => ISLAND_HEADING_TEXT,
            UITextRole.Secondary     => ISLAND_SECONDARY_TEXT,
            UITextRole.Accent        => ISLAND_ACCENT_TEXT,
            UITextRole.Button        => ISLAND_BUTTON_TEXT,
            UITextRole.PrimaryButton => base.GetTextStyle(UITextRole.PrimaryButton),
            UITextRole.Input         => ISLAND_INPUT_TEXT,
            UITextRole.Placeholder   => ISLAND_PLACEHOLDER_TEXT,
            _                        => ISLAND_BODY_TEXT
        };

    public override ButtonStyleSpec GetButtonSpec(ButtonStyle style) =>
        style switch
        {
            ButtonStyle.ButtonB   => base.GetButtonSpec(ButtonStyle.ButtonB),
            ButtonStyle.IconFrame => ISLAND_BUTTON_ICON_FRAME,
            ButtonStyle.ListItem  => ISLAND_BUTTON_LIST_ITEM,
            _                     => ISLAND_BUTTON_A
        };

    public override SeparatorStyleSpec GetSeparatorSpec(SeparatorKind kind) =>
        kind switch
        {
            SeparatorKind.Header   => ISLAND_SEPARATOR_HEADER,
            SeparatorKind.Dashed   => ISLAND_SEPARATOR_DASHED,
            SeparatorKind.Vertical => base.GetSeparatorSpec(SeparatorKind.Vertical),
            _                      => ISLAND_SEPARATOR_HEADER
        };

    public override NineGridSpec GetSurfaceSpec(SurfaceKind kind) =>
        kind switch
        {
            SurfaceKind.Inset     => ISLAND_SURFACE_INSET,
            SurfaceKind.Card      => ISLAND_SURFACE_CARD,
            SurfaceKind.Highlight => ISLAND_SURFACE_HIGHLIGHT,
            SurfaceKind.HeaderBar => ISLAND_SURFACE_HEADER_BAR,
            _                     => ISLAND_SURFACE_PANEL
        };

    #region 常量

    private const string WINDOW_TEXTURE        = "ui/uld/Mji_Window.tex";
    private const string TEXT_INPUT_TEXTURE    = "ui/uld/MJITextInputA.tex";
    private const string WINDOW_BUTTON_TEXTURE = "ui/uld/WindowA_Button.tex";

    private static readonly WindowMetricsSpec METRICS = new
    (
        new Vector4(36.0f, 32.0f, 36.0f, 32.0f),
        new Vector2(320.0f, 256.0f),
        32.0f,
        new Vector2(24.0f, 20.0f),
        52.0f,
        Vector2.Zero,
        10.0f,
        new Vector2(1.0f,  2.0f),
        new Vector2(45.0f, 14.0f),
        new Vector2(65.0f, 14.0f),
        24.0f,
        36.0f
    );

    private static readonly TextStyleSpec ISLAND_TITLE_TEXT = new
    (
        FontType.TrumpGothic,
        23,
        24,
        68,
        7,
        TextFlags.Ellipsis
    );

    private static readonly TextStyleSpec ISLAND_SUBTITLE_TEXT = new
    (
        FontType.Axis,
        12,
        24,
        30,
        7,
        TextFlags.Ellipsis
    );

    private static readonly TextStyleSpec ISLAND_HEADING_TEXT = new
    (
        FontType.Axis,
        16,
        24,
        68,
        7
    );

    private static readonly TextStyleSpec ISLAND_BODY_TEXT = new
    (
        FontType.Axis,
        14,
        20,
        68,
        7
    );

    private static readonly TextStyleSpec ISLAND_SECONDARY_TEXT = new
    (
        FontType.Axis,
        12,
        18,
        30,
        7
    );

    private static readonly TextStyleSpec ISLAND_ACCENT_TEXT = new
    (
        FontType.Axis,
        14,
        20,
        18,
        7
    );

    private static readonly TextStyleSpec ISLAND_BUTTON_TEXT = new
    (
        FontType.Axis,
        12,
        20,
        50,
        7
    );

    private static readonly TextStyleSpec ISLAND_INPUT_TEXT = new
    (
        FontType.Axis,
        12,
        14,
        1,
        1
    );

    private static readonly TextStyleSpec ISLAND_PLACEHOLDER_TEXT = new
    (
        FontType.Axis,
        12,
        14,
        30,
        7
    );

    private static readonly CloseButtonStyleSpec ISLAND_CLOSE_BUTTON = new
    (
        new Vector2(40.0f, 40.0f),
        new TextureSlice(WINDOW_BUTTON_TEXTURE, Vector2.Zero, new Vector2(28.0f, 28.0f)),
        new Vector2(6.0f, 5.0f),
        new TextureSlice(WINDOW_TEXTURE, new Vector2(300.0f, 106.0f), new Vector2(40.0f, 40.0f)),
        new Vector2(8.0f,  7.0f),
        new Vector2(24.0f, 24.0f)
    );

    private static readonly ButtonStyleSpec ISLAND_BUTTON_A = new
    (
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(304.0f, 348.0f), new Vector2(100.0f, 28.0f), new Vector4(0.0f, 0.0f, 16.0f, 16.0f)),
        new Vector2(100.0f, 28.0f),
        new Vector2(16.0f,  4.0f),
        new Vector2(16.0f,  3.0f),
        UITextRole.Button
    );

    private static readonly ButtonStyleSpec ISLAND_BUTTON_ICON_FRAME = new
    (
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(306.0f, 222.0f), new Vector2(44.0f, 44.0f), new Vector4(10.0f)),
        new Vector2(44.0f, 44.0f),
        new Vector2(8.0f,  8.0f),
        new Vector2(8.0f,  8.0f),
        UITextRole.Button
    );

    private static readonly ButtonStyleSpec ISLAND_BUTTON_LIST_ITEM = new
    (
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(220.0f, 128.0f), new Vector2(64.0f, 22.0f), new Vector4(0.0f, 0.0f, 16.0f, 1.0f)),
        new Vector2(160.0f, 22.0f),
        new Vector2(10.0f,  1.0f),
        new Vector2(10.0f,  1.0f),
        UITextRole.Body
    );

    private static readonly RadioButtonStyleSpec ISLAND_RADIO_BUTTON = new
    (
        new TextureSlice("ui/uld/RadioButtonA.tex", Vector2.Zero, new Vector2(16.0f, 16.0f), WrapMode.Tile),
        new TextureSlice("ui/uld/RadioButtonA.tex", new Vector2(16.0f,               0.0f),  new Vector2(16.0f,  16.0f), WrapMode.Tile),
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(248.0f,                      170.0f), new Vector2(88.0f, 26.0f), new Vector4(0.0f, 0.0f, 16.0f, 16.0f)),
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(248.0f,                      196.0f), new Vector2(88.0f, 26.0f), new Vector4(0.0f, 0.0f, 16.0f, 16.0f)),
        new Vector2(88.0f, 26.0f),
        UITextRole.Body,
        UITextRole.Button
    );

    private static readonly DropDownStyleSpec ISLAND_DROP_DOWN = new
    (
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(248.0f, 348.0f), new Vector2(44.0f, 24.0f), new Vector4(0.0f, 0.0f, 16.0f, 16.0f)),
        new TextureSlice(WINDOW_TEXTURE, new Vector2(292.0f,    348.0f), new Vector2(12.0f, 12.0f)),
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(248.0f, 222.0f), new Vector2(58.0f, 58.0f), new Vector4(12.0f)),
        24.0f,
        UITextRole.Button
    );

    private static readonly TextInputStyleSpec ISLAND_TEXT_INPUT = new
    (
        NineGridSpec.Single(WINDOW_TEXTURE,     new Vector2(400.0f, 320.0f), new Vector2(24.0f, 24.0f), new Vector4(10.0f)),
        NineGridSpec.Single(TEXT_INPUT_TEXTURE, Vector2.Zero,                new Vector2(24.0f, 24.0f), new Vector4(10.0f)),
        new TextureSlice(TEXT_INPUT_TEXTURE, new Vector2(68.0f,                                 0.0f), new Vector2(4.0f,    24.0f)),
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(248.0f,                                 222.0f), new Vector2(58.0f, 58.0f), new Vector4(12.0f)),
        UITextRole.Input,
        UITextRole.Placeholder,
        67
    );

    private static readonly NumericInputStyleSpec ISLAND_NUMERIC_INPUT = new
    (
        NineGridSpec.Single(WINDOW_TEXTURE,     new Vector2(400.0f, 320.0f), new Vector2(24.0f, 24.0f), new Vector4(10.0f)),
        NineGridSpec.Single(TEXT_INPUT_TEXTURE, Vector2.Zero,                new Vector2(24.0f, 24.0f), new Vector4(10.0f)),
        new TextureSlice(TEXT_INPUT_TEXTURE, new Vector2(68.0f,                                 0.0f),   new Vector2(4.0f,  24.0f)),
        new TextureSlice(WINDOW_TEXTURE,     new Vector2(344.0f,                                320.0f), new Vector2(28.0f, 28.0f)),
        new TextureSlice(WINDOW_TEXTURE,     new Vector2(372.0f,                                320.0f), new Vector2(28.0f, 28.0f)),
        UITextRole.Input,
        67
    );

    private static readonly ScrollBarStyleSpec ISLAND_SCROLL_BAR = new
    (
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(324.0f, 146.0f), new Vector2(8.0f, 16.0f), new Vector4(4.0f, 4.0f, 0.0f, 0.0f)),
        8.0f
    );

    private static readonly ListItemStyleSpec ISLAND_LIST_ITEM = new
    (
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(220.0f, 128.0f), new Vector2(64.0f, 22.0f), new Vector4(6.0f, 6.0f, 16.0f, 1.0f)),
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(220.0f, 106.0f), new Vector2(64.0f, 22.0f), new Vector4(6.0f, 6.0f, 16.0f, 1.0f)),
        22.0f,
        UITextRole.Body
    );

    private static readonly SeparatorStyleSpec ISLAND_SEPARATOR_HEADER = SeparatorStyleSpec.FromNineGrid
    (
        NineGridSpec.Single(WINDOW_TEXTURE, new Vector2(220.0f, 150.0f), new Vector2(64.0f, 12.0f), new Vector4(0.0f, 0.0f, 30.0f, 30.0f)),
        12.0f
    );

    private static readonly SeparatorStyleSpec ISLAND_SEPARATOR_DASHED = SeparatorStyleSpec.FromTile
    (
        new TextureSlice(WINDOW_TEXTURE, new Vector2(220.0f, 162.0f), new Vector2(24.0f, 6.0f), WrapMode.Tile),
        6.0f
    );

    private static readonly NineGridSpec ISLAND_SURFACE_PANEL = NineGridSpec.Single
    (
        WINDOW_TEXTURE,
        new Vector2(248.0f, 280.0f),
        new Vector2(44.0f,  44.0f),
        new Vector4(10.0f)
    );

    private static readonly NineGridSpec ISLAND_SURFACE_INSET = NineGridSpec.Single
    (
        WINDOW_TEXTURE,
        new Vector2(408.0f, 168.0f),
        new Vector2(18.0f,  18.0f),
        new Vector4(8.0f)
    );

    private static readonly NineGridSpec ISLAND_SURFACE_CARD = NineGridSpec.Single
    (
        WINDOW_TEXTURE,
        new Vector2(306.0f, 222.0f),
        new Vector2(44.0f,  44.0f),
        new Vector4(10.0f)
    );

    private static readonly NineGridSpec ISLAND_SURFACE_HIGHLIGHT = NineGridSpec.Single
    (
        WINDOW_TEXTURE,
        new Vector2(336.0f, 150.0f),
        new Vector2(72.0f,  72.0f),
        new Vector4(20.0f)
    );

    private static readonly NineGridSpec ISLAND_SURFACE_HEADER_BAR = NineGridSpec.Single
    (
        WINDOW_TEXTURE,
        new Vector2(0.0f,   376.0f),
        new Vector2(424.0f, 24.0f),
        new Vector4(0.0f, 0.0f, 24.0f, 24.0f)
    );

    #endregion
}
