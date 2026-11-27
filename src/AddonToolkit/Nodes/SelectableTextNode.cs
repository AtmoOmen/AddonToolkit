using System.Numerics;
using AddonToolkit.Classes;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     Further specialization of <see cref="SelectableNode" /> implementing a string display.
/// </summary>
public class SelectableTextNode : SelectableNode
{
    /// <summary>
    ///     Constructs a new <see cref="SelectableTextNode" />
    /// </summary>
    public SelectableTextNode()
    {
        TextNode = new TextNode();
        AddNode
        (
            TextNode,
            new LayoutItemOptions
            {
                Offset = new Vector2(6.0f, 0.0f)
            }
        );
    }

    /// <summary>
    ///     Not intended for public use, but it's here if you absolutely need it.
    /// </summary>
    public TextNode TextNode { get; }

    /// <summary>
    ///     Gets or sets the displayed string.
    /// </summary>
    public ReadOnlySeString String
    {
        get => TextNode.String;
        set => TextNode.String = value;
    }
}
