using System.Numerics;
using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Component.GUI;
using AddonToolkit.BaseTypes;
using AddonToolkit.Interfaces;
using Lumina.Data.Parsing.Uld;
using Lumina.Text.ReadOnly;

namespace AddonToolkit.Nodes;

/// <summary>
///     Implementation of the games TextNode.
/// </summary>
public unsafe partial class TextNode : NodeBase<AtkTextNode>, ITextNode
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
        TextColorID        = 8;
        TextOutlineColorID = 7;
        FontSize           = 12;
        FontType           = FontType.Axis;
        LineSpacing        = 14;
        AlignmentType      = AlignmentType.TopLeft;

        if (AtkStage.Instance()->AtkUIColorHolder->ActiveColorThemeType is 0)
            AddTextFlags(TextFlags.Emboss);

        UseThemeEmboss = true;
    }

    /// <inheritdoc />
    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();
        UpdateText();
    }

    /// <inheritdoc />
    public Vector4 TextColor
    {
        get => Node->TextColor.ToVector4();
        set
        {
            TextColorID     = null;
            Node->TextColor = value.ToByteColor();
        }
    }

    /// <inheritdoc />
    public Vector4 TextOutlineColor
    {
        get => Node->EdgeColor.ToVector4();
        set
        {
            TextOutlineColorID = null;
            Node->EdgeColor    = value.ToByteColor();
        }
    }

    /// <inheritdoc />
    public Vector4 BackgroundColor
    {
        get => Node->BackgroundColor.ToVector4();
        set
        {
            BackgroundColorID     = null;
            Node->BackgroundColor = value.ToByteColor();
        }
    }

    /// <inheritdoc />
    public uint SelectStart
    {
        get => Node->SelectStart;
        set => Node->SelectStart = value;
    }

    /// <inheritdoc />
    public uint SelectEnd
    {
        get => Node->SelectEnd;
        set => Node->SelectEnd = value;
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public FontType FontType
    {
        get => Node->FontType;
        set
        {
            if (Node->FontType == value) return;

            Node->SetFont(value);
            UpdateText();
        }
    }

    /// <inheritdoc />
    public TextFlags TextFlags
    {
        get => Node->TextFlags;
        set
        {
            if (Node->TextFlags == value) return;

            Node->TextFlags = value;
            UseThemeEmboss  = (value & TextFlags.Emboss) != 0;
            UpdateText();
        }
    }

    /// <inheritdoc />
    public uint FontSize
    {
        get => Node->FontSize;
        set
        {
            if (Node->FontSize == value) return;

            Node->FontSize = (byte)value;
            UpdateText();
        }
    }

    /// <inheritdoc />
    public uint LineSpacing
    {
        get => Node->LineSpacing;
        set
        {
            if (Node->LineSpacing == value) return;

            Node->LineSpacing = (byte)value;
            UpdateText();
        }
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public NodeData.SheetType SheetType
    {
        get => (NodeData.SheetType)Node->SheetType;
        set => Node->SheetType = (byte)value;
    }

    /// <inheritdoc />
    public uint TextId
    {
        get => Node->TextId;
        set => Node->TextId = value;
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public void AddTextFlags
    (
        params TextFlags[] flags
    )
    {
        foreach (var flag in flags)
        {
            Node->TextFlags |= flag;
            if ((flag & TextFlags.Emboss) != 0)
                UseThemeEmboss = true;
        }

        UpdateText();
    }

    /// <inheritdoc />
    public void RemoveTextFlags
    (
        params TextFlags[] flags
    )
    {
        foreach (var flag in flags)
        {
            Node->TextFlags &= ~flag;
            if ((flag & TextFlags.Emboss) != 0)
                UseThemeEmboss = false;
        }

        UpdateText();
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public Vector2 GetTextDrawSize
    (
        ReadOnlySeString text,
        bool             considerScale = true
    )
    {
        using var builder = new RentedSeStringBuilder();

        ushort sizeX = 0;
        ushort sizeY = 0;

        fixed (byte* ptr = builder.Append(text).GetViewAsSpan())
            Node->GetTextDrawSize(&sizeX, &sizeY, ptr, considerScale: considerScale);

        return new Vector2(sizeX, sizeY);
    }

    /// <inheritdoc />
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

        using var builder = new RentedSeStringBuilder();
        Node->SetText(builder.Append(originalString).GetViewAsSpan());

        currentText = Node->GetText().AsSpan();
        if (!currentText.SequenceEqual(renderedText))
            renderedText = [.. currentText];

        if (ResNode->Visible != previousVisible ||
            ResNode->Size    != previousSize)
            NotifyParentLayoutInvalidated();
    }
}
