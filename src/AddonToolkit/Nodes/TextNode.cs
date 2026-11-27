using System.Numerics;
using FFXIVClientStructs.FFXIV.Component.GUI;
using AddonToolkit.BaseTypes;
using Lumina.Data.Parsing.Uld;
using Lumina.Text;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     Implementation of the games TextNode.
/// </summary>
public unsafe partial class TextNode : NodeBase<AtkTextNode>
{
    private ReadOnlySeString originalString;
    private byte[]           renderedText = [];

    /// <summary>
    ///     Constructs a new <see cref="TextNode" />
    /// </summary>
    /// <remarks>
    ///     This will default various properties to standard values
    ///     and colors for the theme that was active when this was constructed.
    /// </remarks>
    public TextNode() : base(NodeType.Text)
    {
        AlignmentType = AlignmentType.TopLeft;
        ApplyRoleStyle(ResolvedStyle);
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        UpdateText();
    }

    public Vector4 TextColor
    {
        get => Node->TextColor.ToVector4();
        set
        {
            MarkOverride(TextStyleOverride.TextColor);
            TextColorID     = null;
            Node->TextColor = value.ToByteColor();
        }
    }

    public Vector4 TextOutlineColor
    {
        get => Node->EdgeColor.ToVector4();
        set
        {
            MarkOverride(TextStyleOverride.OutlineColor);
            TextOutlineColorID = null;
            Node->EdgeColor    = value.ToByteColor();
        }
    }

    public Vector4 BackgroundColor
    {
        get => Node->BackgroundColor.ToVector4();
        set
        {
            BackgroundColorID     = null;
            Node->BackgroundColor = value.ToByteColor();
        }
    }

    public uint SelectStart
    {
        get => Node->SelectStart;
        set => Node->SelectStart = value;
    }

    public uint SelectEnd
    {
        get => Node->SelectEnd;
        set => Node->SelectEnd = value;
    }

    public AlignmentType AlignmentType
    {
        get => Node->AlignmentType;
        set
        {
            if (Node->AlignmentType == value) return;

            Node->SetAlignment(value);
            UpdateText();
        }
    }

    public FontType FontType
    {
        get => Node->FontType;
        set
        {
            MarkOverride(TextStyleOverride.FontType);
            if (Node->FontType == value) return;

            Node->SetFont(value);
            UpdateText();
        }
    }

    public TextFlags TextFlags
    {
        get => Node->TextFlags;
        set
        {
            MarkOverride(TextStyleOverride.TextFlags | TextStyleOverride.Emboss);
            if (Node->TextFlags == value) return;

            Node->TextFlags = value;
            UseThemeEmboss  = (value & TextFlags.Emboss) != 0;
            UpdateText();
        }
    }

    public uint FontSize
    {
        get => Node->FontSize;
        set
        {
            MarkOverride(TextStyleOverride.FontSize);
            if (Node->FontSize == value) return;

            Node->FontSize = (byte)value;
            UpdateText();
        }
    }

    public uint LineSpacing
    {
        get => Node->LineSpacing;
        set
        {
            MarkOverride(TextStyleOverride.LineSpacing);
            if (Node->LineSpacing == value) return;

            Node->LineSpacing = (byte)value;
            UpdateText();
        }
    }

    public uint CharSpacing
    {
        get => Node->CharSpacing;
        set
        {
            if (Node->CharSpacing == value) return;

            Node->CharSpacing = (byte)value;
            UpdateText();
        }
    }

    public NodeData.SheetType SheetType
    {
        get => (NodeData.SheetType)Node->SheetType;
        set => Node->SheetType = (byte)value;
    }

    public uint TextId
    {
        get => Node->TextId;
        set => Node->TextId = value;
    }

    public ReadOnlySeString String
    {
        get => new(Node->GetText().AsSpan());
        set
        {
            UpdateText(value);
            OnStringUpdated?.Invoke();
        }
    }

    /// <summary>
    ///     Action that is invoked when <see cref="String" /> is written to.
    /// </summary>
    public Action? OnStringUpdated { get; set; }

    public void AddTextFlags
    (
        params TextFlags[] flags
    )
    {
        MarkOverride(TextStyleOverride.TextFlags);

        foreach (var flag in flags)
        {
            Node->TextFlags |= flag;

            if ((flag & TextFlags.Emboss) != 0)
            {
                MarkOverride(TextStyleOverride.Emboss);
                UseThemeEmboss = true;
            }
        }

        UpdateText();
    }

    public void RemoveTextFlags
    (
        params TextFlags[] flags
    )
    {
        MarkOverride(TextStyleOverride.TextFlags);

        foreach (var flag in flags)
        {
            Node->TextFlags &= ~flag;

            if ((flag & TextFlags.Emboss) != 0)
            {
                MarkOverride(TextStyleOverride.Emboss);
                UseThemeEmboss = false;
            }
        }

        UpdateText();
    }

    public void SetNumber
    (
        int  number,
        bool showCommas   = false,
        bool showPlusSign = false,
        int  digits       = 0,
        bool zeroPad      = false
    )
    {
        var previousVisible = ResNode->Visible;
        var previousSize    = ResNode->Size;

        Node->SetNumber(number, showCommas, showPlusSign, (byte)digits, zeroPad);

        if (ResNode->Visible != previousVisible ||
            ResNode->Size    != previousSize)
            NotifyParentLayoutInvalidated();
    }

    public Vector2 GetTextDrawSize
    (
        ReadOnlySeString text,
        bool             considerScale = true
    )
    {
        using var _ = SeStringBuilder.Rent(out var builder);

        ushort sizeX = 0;
        ushort sizeY = 0;

        fixed (byte* ptr = builder.Append(text).GetViewAsSpan())
            Node->GetTextDrawSize(&sizeX, &sizeY, ptr, considerScale: considerScale);

        return new Vector2(sizeX, sizeY);
    }

    public Vector2 GetTextDrawSize
    (
        bool considerScale = true
    )
    {
        ushort sizeX = 0;
        ushort sizeY = 0;

        Node->GetTextDrawSize(&sizeX, &sizeY, considerScale: considerScale);

        return new Vector2(sizeX, sizeY);
    }

    private void UpdateText(ReadOnlySeString? text = null)
    {
        var previousVisible = ResNode->Visible;
        var previousSize    = ResNode->Size;
        var currentText     = Node->GetText().AsSpan();

        if (text is { } source)
            originalString = new ReadOnlySeString(source.Data.ToArray());
        else if (!currentText.SequenceEqual(renderedText))
            originalString = new ReadOnlySeString(currentText.ToArray());

        using var _ = SeStringBuilder.Rent(out var builder);
        Node->SetText(builder.Append(originalString).GetViewAsSpan());

        currentText = Node->GetText().AsSpan();
        if (!currentText.SequenceEqual(renderedText))
            renderedText = [.. currentText];

        if (ResNode->Visible != previousVisible ||
            ResNode->Size    != previousSize)
            NotifyParentLayoutInvalidated();
    }
}
