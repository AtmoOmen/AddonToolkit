using FFXIVClientStructs.FFXIV.Client.System.Memory;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Timelines;

/// <summary>
///     Managed adaptor for native data. Not intended for external use.
/// </summary>
public unsafe class TimelineLabelSetArray : IDisposable
{
    internal AtkTimelineLabelSet*   InternalLabelSetArray = null;
    private  List<TimelineLabelSet> labelSets             = [];

    /// <summary>
    ///     Gets the number of label sets that exist.
    /// </summary>
    public uint Count { get; private set; }

    /// <summary>
    ///     Gets or sets the label sets.
    /// </summary>
    public List<TimelineLabelSet> LabelSets
    {
        get => labelSets;
        set
        {
            foreach (var labelSet in labelSets)
            {
                if (value.Contains(labelSet))
                    continue;

                labelSet.Dispose();
            }

            labelSets = value;
            Resync();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        GC.SuppressFinalize(this);

        foreach (var labelSet in labelSets)
            labelSet.Dispose();

        labelSets.Clear();

        if (InternalLabelSetArray is not null)
        {
            IMemorySpace.Free(InternalLabelSetArray);
            InternalLabelSetArray = null;
        }

        Count = 0;
    }

    private void Resync()
    {
        if (InternalLabelSetArray is not null)
        {
            IMemorySpace.Free(InternalLabelSetArray);
            InternalLabelSetArray = null;
        }

        Count = (uint)labelSets.Count;

        if (labelSets.Count is 0)
            return;

        InternalLabelSetArray = IMemorySpace.GetUISpace()->AllocateZeroedArray<AtkTimelineLabelSet>(labelSets.Count);

        for (var index = 0; index < labelSets.Count; index++)
            InternalLabelSetArray[index] = *labelSets[index].InternalLabelSet;
    }
}
