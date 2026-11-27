using FFXIVClientStructs.FFXIV.Client.System.Memory;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AddonToolkit.Classes;

/// <summary>
///     Managed AtkUldPartsList. For storing and managing multiple AtkUldParts'
/// </summary>
public unsafe class PartsList : IDisposable
{
    /// <summary>
    ///     Internally exposed pointer to the contained PartsList.
    /// </summary>
    internal AtkUldPartsList* InternalPartsList;

    private bool isDisposed;
    private uint partCapacity;

    /// <summary>
    ///     Constructs a new <see cref="PartsList" /> instance.
    /// </summary>
    public PartsList()
    {
        InternalPartsList = IMemorySpace.GetUISpace()->MallocZeroed<AtkUldPartsList>();

        InternalPartsList->Parts     = null;
        InternalPartsList->PartCount = 0;
        InternalPartsList->Id        = MANAGED_PARTS_LIST_ID;
    }

    public AtkUldPart* this
    [
        int index
    ]
    {
        get
        {
            if (InternalPartsList is null ||
                index     < 0             ||
                PartCount <= (uint)index)
                return null;

            return &InternalPartsList->Parts[index];
        }
    }

    public uint Count => PartCount;

    private uint PartCount
    {
        get => InternalPartsList->PartCount;
        set => InternalPartsList->PartCount = value;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (!isDisposed)
        {
            ClearThemeBindings();

            foreach (var partIndex in Enumerable.Range(0, (int)PartCount))
            {
                ref var part = ref InternalPartsList->Parts[partIndex];

                if (part.UldAsset is not null)
                {
                    part.UldAsset->AtkTexture.ReleaseTexture();
                    part.UldAsset->AtkTexture.KernelTexture = null;
                    part.UldAsset->AtkTexture.TextureType   = 0;
                }

                IMemorySpace.Free(part.UldAsset);
                part.UldAsset = null;
            }

            if (InternalPartsList->Parts is not null)
            {
                IMemorySpace.Free(InternalPartsList->Parts);
                InternalPartsList->Parts = null;
            }

            IMemorySpace.Free(InternalPartsList);
            InternalPartsList = null;
            partCapacity      = 0;
        }

        isDisposed = true;
        GC.SuppressFinalize(this);
    }

    internal void RefreshColorTheme()
    {
        if (isDisposed || InternalPartsList == null)
            return;

        for (var i = 0; i < PartCount; i++)
        {
            ref var part       = ref InternalPartsList->Parts[i];
            var     sourcePath = part.ThemeTexturePath;
            if (part.UldAsset == null ||
                sourcePath    == null)
                continue;

            var texture = &part.UldAsset->AtkTexture;
            if (texture->TextureType                     != TextureType.Resource ||
                texture->Resource                        == null                 ||
                texture->Resource->TexFileResourceHandle == null)
                continue;

            var path    = ResolveTexturePath(sourcePath, true);
            var version = texture->Resource->Version;
            var targetPath = version == 1 ?
                                 path :
                                 path.Insert(path.LastIndexOf('.'), "_hr1");
            if (!string.Equals(part.LoadedPath, targetPath, StringComparison.OrdinalIgnoreCase))
                texture->LoadTexture(path, version);
        }
    }

    internal void ClearThemeBindings()
    {
        if (InternalPartsList == null)
            return;

        for (var index = 0; index < PartCount; index++)
            InternalPartsList->Parts[index].ClearThemeBinding();
    }

    public void Clear()
    {
        if (isDisposed ||
            InternalPartsList == null)
            return;

        ClearThemeBindings();

        for (var index = 0; index < PartCount; index++)
        {
            ref var part = ref InternalPartsList->Parts[index];

            if (part.UldAsset is not null)
            {
                part.UldAsset->AtkTexture.ReleaseTexture();
                part.UldAsset->AtkTexture.KernelTexture = null;
                part.UldAsset->AtkTexture.TextureType   = 0;
            }

            IMemorySpace.Free(part.UldAsset);
            part.UldAsset = null;
        }

        PartCount = 0;
    }

    /// <summary>
    ///     Add multiple parts to this PartsList.
    /// </summary>
    /// <param name="items">The parts to add.</param>
    public void Add
    (
        params Part[] items
    )
    {
        EnsureCapacity(PartCount + (uint)items.Length);

        foreach (var part in items)
            AddPart(part);
    }

    /// <summary>
    ///     Add a single part to this PartsList.
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public AtkUldPart* Add
    (
        Part item
    )
    {
        EnsureCapacity(PartCount + 1);

        return AddPart(item);
    }

    public AtkUldPart* GetOrCreate
    (
        int index = 0
    )
    {
        if (InternalPartsList is null ||
            index < 0)
            return null;

        var targetCount = (uint)index + 1;

        if (PartCount < targetCount)
        {
            EnsureCapacity(targetCount);

            while (PartCount < targetCount)
                AddPart(new Part());
        }

        return &InternalPartsList->Parts[index];
    }

    private void EnsureCapacity
    (
        uint capacity
    )
    {
        if (partCapacity >= capacity)
            return;

        var newCapacity = partCapacity switch
        {
            0    => capacity,
            < 4U => 4U,
            _    => partCapacity
        };

        while (newCapacity < capacity)
        {
            if (newCapacity > uint.MaxValue / 2)
            {
                newCapacity = capacity;
                break;
            }

            newCapacity *= 2;
        }

        var newBuffer = IMemorySpace.GetUISpace()->AllocateZeroedArray<AtkUldPart>(newCapacity);

        if (InternalPartsList->Parts is not null)
        {
            IMemorySpace.Copy(InternalPartsList->Parts, newBuffer, PartCount);
            IMemorySpace.Free(InternalPartsList->Parts);
        }

        InternalPartsList->Parts = newBuffer;
        partCapacity             = newCapacity;
    }

    private AtkUldPart* AddPart
    (
        Part item
    )
    {

        ref var newPart = ref InternalPartsList->Parts[PartCount];

        newPart.Width  = (ushort)item.Width;
        newPart.Height = (ushort)item.Height;
        newPart.U      = (ushort)item.U;
        newPart.V      = (ushort)item.V;

        newPart.UldAsset     = IMemorySpace.GetUISpace()->MallocZeroed<AtkUldAsset>();
        newPart.UldAsset->Id = item.Id;
        newPart.UldAsset->AtkTexture.Ctor();
        newPart.LoadTexture(item.TexturePath);

        return &InternalPartsList->Parts[PartCount++];
    }

    #region 常量

    private const uint MANAGED_PARTS_LIST_ID = uint.MaxValue;

    #endregion
}
