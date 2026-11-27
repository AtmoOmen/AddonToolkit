using System.Numerics;
using AddonToolkit.Enums;
using AddonToolkit.Nodes;
using AddonToolkit.Timelines;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Presets;

public sealed class ProgressBarEnemyCastNode : ResNode
{
    private readonly List<ImageNode> interruptNodes = [];

    public ProgressBarEnemyCastNode()
    {
        BackgroundNode = new ImageNode
        {
            TexturePath        = ENEMY_LIST_TEXTURE,
            TextureCoordinates = new Vector2(0.0f,   120.0f),
            TextureSize        = new Vector2(120.0f, 16.0f)
        };
        BackgroundNode.AttachNode(this);

        ProgressBarNode = new ImageNode
        {
            TexturePath        = ENEMY_LIST_TEXTURE,
            TextureCoordinates = new Vector2(0.0f,   104.0f),
            TextureSize        = new Vector2(120.0f, 16.0f),
            OriginX            = 4.0f
        };
        ProgressBarNode.AttachNode(this);

        for (var index = 0; index < INTERRUPT_MAX_COUNT; index++)
        {
            var startFrame = 1          + (index                  * INTERRUPT_FRAME_OFFSET);
            var peakFrame  = startFrame + (INTERRUPT_FRAME_LENGTH / 2);
            var endFrame   = startFrame + INTERRUPT_FRAME_LENGTH;

            var interruptNode = new ImageNode
            {
                TexturePath        = INTERRUPT_TEXTURE,
                TextureCoordinates = new Vector2(0.0f,   160.0f),
                TextureSize        = new Vector2(232.0f, 32.0f),
                WrapMode           = WrapMode.Stretch,
                AddColor           = new Vector3(1.0f, 0.0f, -80.0f / 255.0f),
                Alpha              = 0.0f
            };
            interruptNode.AttachNode(this);

            interruptNode.AddTimeline
            (
                new TimelineBuilder()
                    .BeginFrameSet(startFrame, endFrame)
                    .AddFrame(startFrame, alpha: 0, scale: Vector2.One)
                    .AddFrame(peakFrame,  alpha: (byte)(255 - (index * 75)))
                    .AddFrame(endFrame,   alpha: 0, scale: new Vector2(1.2f, 2.0f))
                    .EndFrameSet()
                    .Build()
            );

            interruptNodes.Add(interruptNode);
        }

        LoadTimelines();
        Progress = 0.0f;
    }

    public ImageNode BackgroundNode { get; }

    public ImageNode ProgressBarNode { get; }

    public IReadOnlyList<ImageNode> InterruptNodes => interruptNodes;

    public bool IsInterruptible
    {
        get;
        set
        {
            field = value;

            if (value)
                Timeline?.PlayAnimation(AtkTimelineJumpBehavior.LoopForever, 1);
            else
                Timeline?.StopAnimation();
        }
    }

    public Vector4 BackgroundColor
    {
        get => BackgroundNode.Color;
        set => BackgroundNode.Color = value;
    }

    public Vector4 BarColor
    {
        get => ProgressBarNode.Color;
        set => ProgressBarNode.Color = value;
    }

    public float Progress
    {
        get;
        set
        {
            field                  = Math.Clamp(value, 0.0f, 1.0f);
            ProgressBarNode.ScaleX = field;
        }
    }

    public override Vector2 PreferredSize => new(120.0f, 16.0f);

    protected override void OnSizeChanged()
    {
        base.OnSizeChanged();

        BackgroundNode.Position  = Vector2.Zero;
        BackgroundNode.Size      = Size;
        ProgressBarNode.Position = Vector2.Zero;
        ProgressBarNode.Size     = Size;

        foreach (var interruptNode in interruptNodes)
        {
            interruptNode.Position = Vector2.Zero;
            interruptNode.Size     = Size;
            interruptNode.Origin   = Size * 0.5f;
        }
    }

    private void LoadTimelines()
    {
        const int TOTAL_FRAMES = 1 + (INTERRUPT_FRAME_OFFSET * (INTERRUPT_MAX_COUNT - 1)) + INTERRUPT_FRAME_LENGTH;

        AddTimeline
        (
            new TimelineBuilder()
                .BeginFrameSet(1, TOTAL_FRAMES)
                .AddLabel(1,            1, AtkTimelineJumpBehavior.Start,       0)
                .AddLabel(TOTAL_FRAMES, 0, AtkTimelineJumpBehavior.LoopForever, 1)
                .EndFrameSet()
                .Build()
        );
    }

    #region 常量

    private const string ENEMY_LIST_TEXTURE     = "ui/uld/EnemyList.tex";
    private const string INTERRUPT_TEXTURE      = "ui/uld/Interrupt.tex";
    private const int    INTERRUPT_FRAME_LENGTH = 30;
    private const int    INTERRUPT_FRAME_OFFSET = 15;
    private const int    INTERRUPT_MAX_COUNT    = 2;

    #endregion
}
