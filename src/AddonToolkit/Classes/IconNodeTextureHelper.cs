using System.Numerics;
using AddonToolkit.Nodes;

namespace AddonToolkit.Classes;

/// <summary>
///     Helper class for loading the many parts of a IconNode. Not intended for external use.
/// </summary>
public static unsafe class IconNodeTextureHelper
{
    /// <summary>
    ///     Loads all iconA frame parts into the provided image node. Not intended for external use.
    /// </summary>
    public static void LoadIconAFrameTexture
    (
        ImageNode image
    )
    {
        image.AddPart(new Part { ID = 0, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f) });
        image.AddPart(new Part { ID = 1, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(48.0f, 0.0f) });
        image.AddPart(new Part { ID = 2, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(0.0f, 48.0f) });
        image.AddPart(new Part { ID = 3, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(48.0f, 48.0f) });
        image.AddPart(new Part { ID = 4, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(0.0f, 96.0f) });
        image.AddPart(new Part { ID = 5, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(48.0f, 96.0f) });
        image.AddPart(new Part { ID = 6, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(96.0f, 0.0f) });
        image.AddPart(new Part { ID = 7, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(144.0f, 0.0f) });
        image.AddPart(new Part { ID = 8, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(192.0f, 0.0f) });
        image.AddPart(new Part { ID = 9, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(96.0f, 48.0f) });
        image.AddPart
            (new Part { ID = 10, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(144.0f, 48.0f) });
        image.AddPart
            (new Part { ID = 11, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(192.0f, 48.0f) });
        image.AddPart
            (new Part { ID = 12, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(96.0f, 96.0f) });
        image.AddPart
            (new Part { ID = 13, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(144.0f, 96.0f) });
        image.AddPart
            (new Part { ID = 14, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(192.0f, 96.0f) });
        image.AddPart
            (new Part { ID = 15, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(192.0f, 114.0f) });
        image.AddPart
            (new Part { ID = 16, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(72.0f, 72.0f), TextureCoordinates = new Vector2(240.0f, 0.0f) });
        image.AddPart
            (new Part { ID = 17, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(64.0f, 64.0f), TextureCoordinates = new Vector2(240.0f, 72.0f) });
        image.AddPart
            (new Part { ID = 18, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(312.0f, 0.0f) });
        image.AddPart
            (new Part { ID = 19, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(312.0f, 48.0f) });
        image.AddPart
            (new Part { ID = 20, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(48.0f, 48.0f), TextureCoordinates = new Vector2(312.0f, 96.0f) });
        image.AddPart
            (new Part { ID = 21, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(210.0f, 114.0f) });
        image.AddPart
            (new Part { ID = 22, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(360.0f, 96.0f) });
        image.AddPart
            (new Part { ID = 23, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(378.0f, 96.0f) });
        image.AddPart
            (new Part { ID = 24, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(360.0f, 114.0f) });
        image.AddPart
            (new Part { ID = 25, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(210.0f, 96.0f) });
        image.AddPart
            (new Part { ID = 26, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(408.0f, 0.0f) });
        image.AddPart
            (new Part { ID = 27, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(408.0f, 18.0f) });
        image.AddPart
            (new Part { ID = 28, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(408.0f, 36.0f) });
        image.AddPart
            (new Part { ID = 29, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(396.0f, 96.0f) });
        image.AddPart
            (new Part { ID = 30, TexturePath = "ui/uld/IconA_Frame.tex", Size = new Vector2(18.0f, 18.0f), TextureCoordinates = new Vector2(396.0f, 114.0f) });
    }

    /// <summary>
    ///     Loads the IconARecast2 Parts into the provided image node. Not intended for external use.
    /// </summary>
    public static void LoadIconARecast2Texture
    (
        ImageNode imageNode
    )
    {
        foreach (var yIndex in Enumerable.Range(0, 9))
        foreach (var xIndex in Enumerable.Range(0, 9))
        {
            var coordinate = new Vector2(xIndex * 44.0f, yIndex * 48.0f);
            imageNode.AddPart
            (
                new Part
                {
                    TexturePath        = "ui/uld/IconA_Recast2.tex",
                    TextureCoordinates = coordinate,
                    Size               = new Vector2(44.0f, 46.0f),
                    ID                 = (uint)(xIndex + yIndex)
                }
            );
        }

        foreach (var yIndex in Enumerable.Range(9, 9))
        foreach (var xIndex in Enumerable.Range(9, 9))
        {
            var coordinate = new Vector2(xIndex * 44.0f, (yIndex - 9) * 48.0f);
            imageNode.AddPart
            (
                new Part
                {
                    TexturePath        = "ui/uld/IconA_Recast2.tex",
                    TextureCoordinates = coordinate,
                    Size               = new Vector2(44.0f, 46.0f),
                    ID                 = (uint)(xIndex + yIndex)
                }
            );
        }
    }

    /// <summary>
    ///     Loads the IconARecast1 Parts into the provided image node. Not intended for external use.
    /// </summary>
    public static void LoadIconARecastTexture
    (
        ImageNode imageNode
    )
    {
        foreach (var yIndex in Enumerable.Range(0, 9))
        foreach (var xIndex in Enumerable.Range(0, 9))
        {
            var coordinate = new Vector2(xIndex * 44.0f, yIndex * 48.0f);
            imageNode.AddPart
            (
                new Part
                {
                    TexturePath        = "ui/uld/IconA_Recast.tex",
                    TextureCoordinates = coordinate,
                    Size               = new Vector2(44.0f, 46.0f),
                    ID                 = (uint)(xIndex + yIndex)
                }
            );
        }
    }
}
