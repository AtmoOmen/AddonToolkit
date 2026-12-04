using FFXIVClientStructs.FFXIV.Client.System.Memory;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Timelines;

/// <summary>
///     Wrapper around an AtkTimelineAnimation array. Not intended for external use.
/// </summary>
public unsafe class TimelineAnimationArray : IDisposable
{
    internal AtkTimelineAnimation* InternalTimelineArray = null;

    private List<TimelineAnimation> timelineAnimations = [];

    /// <summary>
    ///     Gets the number of timeline animations.
    /// </summary>
    public uint Count { get; private set; }

    /// <summary>
    ///     Gets or sets the timeline animations used.
    /// </summary>
    public List<TimelineAnimation> Animations
    {
        get => timelineAnimations;
        set
        {
            foreach (var animation in timelineAnimations)
            {
                if (value.Contains(animation))
                    continue;

                animation.Dispose();
            }

            timelineAnimations = value;
            Resync();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        GC.SuppressFinalize(this);

        foreach (var animation in timelineAnimations)
            animation.Dispose();

        timelineAnimations.Clear();

        if (InternalTimelineArray is not null)
        {
            IMemorySpace.Free(InternalTimelineArray);
            InternalTimelineArray = null;
        }

        Count = 0;
    }

    private void Resync()
    {
        if (InternalTimelineArray is not null)
        {
            IMemorySpace.Free(InternalTimelineArray);
            InternalTimelineArray = null;
        }

        Count = (uint)timelineAnimations.Count;

        if (timelineAnimations.Count is 0)
            return;

        InternalTimelineArray = IMemorySpace.GetUISpace()->AllocateZeroedArray<AtkTimelineAnimation>(timelineAnimations.Count);

        for (var index = 0; index < timelineAnimations.Count; index++)
            InternalTimelineArray[index] = *timelineAnimations[index].InternalAnimation;
    }
}
