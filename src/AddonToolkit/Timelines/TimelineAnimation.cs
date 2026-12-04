using FFXIVClientStructs.FFXIV.Client.System.Memory;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Timelines;

/// <summary>
///     Managed class representing a AtkTimelineAnimation
/// </summary>
public unsafe class TimelineAnimation : IDisposable
{
    internal AtkTimelineAnimation* InternalAnimation;

    private List<TimelineKeyFrame> internalKeyFrames = [];

    /// <summary>
    ///     Constructs a new instance of <see cref="TimelineAnimation" />.
    /// </summary>
    public TimelineAnimation()
    {
        InternalAnimation = IMemorySpace.GetUISpace()->MallocZeroed<AtkTimelineAnimation>();

        InternalAnimation->StartFrameIdx = 0;
        InternalAnimation->EndFrameIdx   = 0;

        foreach (ref var value in InternalAnimation->KeyGroups)
            value.Type = AtkTimelineKeyGroupType.None;
    }

    /// <summary>
    ///     The starting frame index for this animation.
    /// </summary>
    /// <remarks>
    ///     Must be less than <see cref="EndFrameID" />
    /// </remarks>
    public int StartFrameID
    {
        get => InternalAnimation->StartFrameIdx;
        set => InternalAnimation->StartFrameIdx = (ushort)value;
    }

    /// <summary>
    ///     The ending frame index for this animation.
    /// </summary>
    /// <remarks>
    ///     Must be greater than <see cref="StartFrameID" />
    /// </remarks>
    public int EndFrameID
    {
        get => InternalAnimation->EndFrameIdx;
        set => InternalAnimation->EndFrameIdx = (ushort)value;
    }

    /// <summary>
    ///     Gets or sets the keyframes used.
    /// </summary>
    /// <remarks>
    ///     Use <see cref="TimelineBuilder" /> to more easily edit keyframes.
    /// </remarks>
    public List<TimelineKeyFrame> KeyFrames
    {
        get => internalKeyFrames;
        set
        {
            internalKeyFrames = value;
            Resync();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (InternalAnimation is null)
            return;

        GC.SuppressFinalize(this);

        foreach (ref var spanGroup in InternalAnimation->KeyGroups)
        {
            if (spanGroup.KeyFrames is null)
                continue;

            IMemorySpace.Free(spanGroup.KeyFrames);
            spanGroup.KeyFrames     = null;
            spanGroup.KeyFrameCount = 0;
        }

        IMemorySpace.Free(InternalAnimation);
        InternalAnimation = null;

        internalKeyFrames.Clear();
    }

    private void Resync()
    {
        if (InternalAnimation is null)
            return;

        foreach (ref var spanGroup in InternalAnimation->KeyGroups)
        {
            if (spanGroup.KeyFrames is not null)
                IMemorySpace.Free(spanGroup.KeyFrames);

            spanGroup.KeyFrames     = null;
            spanGroup.KeyFrameCount = 0;
            spanGroup.Type          = AtkTimelineKeyGroupType.None;
        }

        if (internalKeyFrames.Count is 0) return;

        foreach (var keyFrameSet in internalKeyFrames.GroupBy(frame => frame.GroupSelector))
        {
            var keyFrames = keyFrameSet.ToArray();

            ref var keyFrameGroup = ref InternalAnimation->KeyGroups[(int)keyFrameSet.Key];

            keyFrameGroup.Type      = keyFrames[0].GroupType;
            keyFrameGroup.KeyFrames = IMemorySpace.GetUISpace()->AllocateZeroedArray<AtkTimelineKeyFrame>(keyFrames.Length);

            for (var index = 0; index < keyFrames.Length; index++)
                keyFrameGroup.KeyFrames[index] = keyFrames[index];

            keyFrameGroup.KeyFrameCount = (ushort)keyFrames.Length;
        }
    }
}
