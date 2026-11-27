using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Nodes;
using Lumina.Excel.Sheets;
using OmenTools.Extensions;
using OmenTools.Interop.Game.Lumina;

namespace AddonToolkit.Presets;

public sealed class DyeSwatchNode : LayerLayoutNode
{
    private readonly ImageNode fillNode;
    private readonly ImageNode metallicNode;
    private readonly ImageNode frameNode;
    private readonly ImageNode selectedNode;
    private readonly bool      isCircle;

    public DyeSwatchNode(bool isCircle = false)
    {
        this.isCircle = isCircle;

        var fillCoordinates = isCircle ?
                                  Vector2.Zero :
                                  new Vector2(0.0f, 48.0f);
        var partSize = isCircle ?
                           new Vector2(48.0f, 48.0f) :
                           new Vector2(40.0f, 40.0f);
        var frameCoordinates = isCircle ?
                                   new Vector2(48.0f, 0.0f) :
                                   new Vector2(40.0f, 48.0f);
        var selectedCoordinates = isCircle ?
                                      new Vector2(96.0f, 0.0f) :
                                      new Vector2(80.0f, 48.0f);

        fillNode = new ImageNode
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = fillCoordinates,
            TextureSize        = partSize,
            WrapMode           = WrapMode.Stretch
        };

        metallicNode = new ImageNode
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = new Vector2(48.0f, 88.0f),
            TextureSize        = new Vector2(40.0f, 40.0f),
            WrapMode           = WrapMode.Stretch,
            Alpha              = METALLIC_ALPHA,
            IsVisible          = false
        };

        frameNode = new ImageNode
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = frameCoordinates,
            TextureSize        = partSize,
            WrapMode           = WrapMode.Stretch
        };

        selectedNode = new ImageNode
        {
            TexturePath        = TEXTURE_PATH,
            TextureCoordinates = selectedCoordinates,
            TextureSize        = partSize,
            WrapMode           = WrapMode.Stretch,
            IsVisible          = false
        };

        AddNodes([fillNode, metallicNode, frameNode, selectedNode]);
    }

    public Vector4 SwatchColor
    {
        get => fillNode.Color;
        set => fillNode.Color = value;
    }

    public bool IsMetallic
    {
        get => metallicNode.IsVisible;
        set => metallicNode.IsVisible = value;
    }

    public bool IsSelected
    {
        get => selectedNode.IsVisible;
        set => selectedNode.IsVisible = value;
    }

    public bool IsRainbow
    {
        get;
        set
        {
            field = value;

            if (value)
            {
                fillNode.TextureCoordinates = new Vector2(0.0f,  88.0f);
                fillNode.TextureSize        = new Vector2(48.0f, 48.0f);
                fillNode.Color              = Vector4.One;
            }
            else
            {
                fillNode.TextureCoordinates = isCircle ?
                                                  Vector2.Zero :
                                                  new Vector2(0.0f, 48.0f);
                fillNode.TextureSize = isCircle ?
                                           new Vector2(48.0f, 48.0f) :
                                           new Vector2(40.0f, 40.0f);
            }
        }
    }

    public void SetStain(Stain stain)
    {
        IsRainbow   = false;
        SwatchColor = stain.Color.ReverseToVector4();
        IsMetallic  = stain.IsMetallic;
    }

    public bool SetStain(uint stainID)
    {
        if (!LuminaGetter.TryGetRow<Stain>(stainID, out var stain))
            return false;

        SetStain(stain);
        return true;
    }

    #region 常量

    private const string TEXTURE_PATH   = "ui/uld/ListColorChooser.tex";
    private const float  METALLIC_ALPHA = 0.72f;

    #endregion
}
