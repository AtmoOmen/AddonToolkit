using FFXIVClientStructs.FFXIV.Client.System.Memory;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Timelines;

/// <summary>
///     Managed adaptor to the native structs. Not intended for external use.
/// </summary>
public unsafe class TimelineLabelSet : IDisposable
{
    internal AtkTimelineLabelSet* InternalLabelSet;

    private List<TimelineKeyFrame> internalKeyFrames = [];

    /// <summary>
    ///     Constructs a new <see cref="TimelineLabelSet" />
    /// </summary>
    public TimelineLabelSet()
    {
        InternalLabelSet = IMemorySpace.GetUISpace()->MallocZeroed<AtkTimelineLabelSet>();

        InternalLabelSet->StartFrameIdx      = 0;
        InternalLabelSet->EndFrameIdx        = 0;
        InternalLabelSet->LabelKeyGroup.Type = AtkTimelineKeyGroupType.Label;
    }

    /// <summary>
    ///     Gets or sets start frame id.
    /// </summary>
    public int StartFrameID
    {
        get => InternalLabelSet->StartFrameIdx;
        set => InternalLabelSet->StartFrameIdx = (ushort)value;
    }

    /// <summary>
    ///     Gets or sets end frame id.
    /// </summary>
    public int EndFrameID
    {
        get => InternalLabelSet->EndFrameIdx;
        set => InternalLabelSet->EndFrameIdx = (ushort)value;
    }

    /// <summary>
    ///     Gets or sets the keyframe label sets.
    /// </summary>
    public List<TimelineKeyFrame> Labels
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
        if (InternalLabelSet is null)
            return;

        GC.SuppressFinalize(this);

        ref var keyGroup = ref InternalLabelSet->LabelKeyGroup;

        if (keyGroup.KeyFrames is not null)
        {
            IMemorySpace.Free(keyGroup.KeyFrames);
            keyGroup.KeyFrames     = null;
            keyGroup.KeyFrameCount = 0;
        }

        IMemorySpace.Free(InternalLabelSet);
        InternalLabelSet = null;

        internalKeyFrames.Clear();
    }

    private void Resync()
    {
        if (InternalLabelSet is null)
            return;

        ref var keyGroup = ref InternalLabelSet->LabelKeyGroup;

        if (keyGroup.KeyFrames is not null)
        {
            IMemorySpace.Free(keyGroup.KeyFrames);
            keyGroup.KeyFrames = null;
        }

        keyGroup.KeyFrameCount = (ushort)internalKeyFrames.Count;

        if (internalKeyFrames.Count is 0)
            return;

        keyGroup.KeyFrames = IMemorySpace.GetUISpace()->AllocateZeroedArray<AtkTimelineKeyFrame>(internalKeyFrames.Count);

        var index = 0;

        foreach (var keyFrame in internalKeyFrames)
        {
            keyGroup.KeyFrames[index] = keyFrame;
            index++;
        }
    }
}
