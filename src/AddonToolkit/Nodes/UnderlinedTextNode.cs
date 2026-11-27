using AddonToolkit.Classes;
using AddonToolkit.Enums;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     A <see cref="TextNode" /> with a <see cref="HorizontalLineNode" /> underneath it for stylish texting.
/// </summary>
public class UnderlinedTextNode : LayerLayoutNode
{
    /// <summary>
    ///     Constructs a new <see cref="UnderlinedTextNode" />
    /// </summary>
    public UnderlinedTextNode()
    {
        using var scope = SuspendLayout();

        LabelTextNode = new CategoryTextNode();
        AddNode
        (
            LabelTextNode,
            new LayoutItemOptions
            {
                Margin = LayoutEdges.FromBottom(4.0f)
            }
        );

        LineNode = new HorizontalLineNode
        {
            Height = 4.0f
        };
        AddNode
        (
            LineNode,
            new LayoutItemOptions
            {
                HorizontalAlign = LayoutAlignment.Start,
                VerticalAlign   = LayoutAlignment.End,
                Margin          = LayoutEdges.FromBottom(4.0f)
            }
        );
    }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public CategoryTextNode LabelTextNode { get; }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public HorizontalLineNode LineNode { get; }

    /// <summary>
    ///     Gets or sets the displayed string.
    /// </summary>
    public ReadOnlySeString String
    {
        get => LabelTextNode.String;
        set
        {
            LabelTextNode.String = value;
            RecalculateLineSize();
        }
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        RecalculateLineSize();
    }

    private void RecalculateLineSize()
    {
        var textSize = LabelTextNode.GetTextDrawSize();
        LineNode.Width = textSize.X + 32.0f;
    }
}
