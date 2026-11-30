namespace AddonToolkit.BaseTypes;

public unsafe partial class NativeAddon
{
    /// <summary>
    ///     Disables the close button. Use with caution.
    /// </summary>
    public bool DisableClose
    {
        get;
        set
        {
            field = value;

            if (InternalAddon is not null)
            {
                InternalAddon->ShouldFireCallbackAndHideOrClose = value;
            }
        }
    }

    /// <summary>
    ///     Disables closing animation. (But doesn't actually...)
    /// </summary>
    public bool DisableCloseTransition
    {
        get;
        set
        {
            field = value;

            if (InternalAddon is not null)
            {
                InternalAddon->DisableHideTransition = value;
            }
        }
    }

    /// <summary>
    ///     Gets or sets whether right-clicking the header should show a context menu, for scaling or resetting this addon.
    /// </summary>
    public bool EnableContextMenu
    {
        get;
        set
        {
            field = value;

            if (InternalAddon is not null)
            {
                InternalAddon->EnableTitleBarContextMenu = value;
            }
        }
    } = true;

    /// <summary>
    ///     Gets or sets whether this window should be able to be dragged off-screen.
    /// </summary>
    public bool DisableClamping
    {
        get;
        set
        {
            field = value;

            if (InternalAddon is not null)
            {
                InternalAddon->Flags1A3.UpdateFlag((byte)(1 << 5), value);
            }
        }
    } = true;

    /// <summary>
    ///     Gets or sets whether the context menu for this addon should allow changing the scale.
    /// </summary>
    public bool DisableScaleContextOption
    {
        get;
        set
        {
            field = value;

            if (InternalAddon is not null)
            {
                InternalAddon->DisableUserScaling = value;
            }
        }
    }

    /// <summary>
    ///     Gets or sets whether this addon should close when esc is pressed with no windows focused.
    /// </summary>
    public bool RespectCloseAll { get; set; } = true;

    /// <summary>
    ///     Gets or sets whether this addon should ignore AtkUnitBase.GlobalScale.
    /// </summary>
    public bool IgnoreGlobalScale { get; set; } = false;

    /// <summary>
    ///     获取或设置是否启用原生裁剪碰撞检测。
    /// </summary>
    public bool EnableCollisionClipping
    {
        get;
        set
        {
            field = value;

            if (InternalAddon is not null)
                InternalAddon->EnableCollisionClipping = value;
        }
    } = true;

    private void UpdateFlags()
    {

        // Disable Native AddonConfig
        InternalAddon->DisableAddonConfig               = true;
        InternalAddon->ShouldFireCallbackAndHideOrClose = DisableClose;
        InternalAddon->DisableHideTransition            = DisableCloseTransition;
        InternalAddon->EnableTitleBarContextMenu        = EnableContextMenu;
        InternalAddon->DisableUserScaling               = DisableScaleContextOption;
        InternalAddon->EnableCollisionClipping          = EnableCollisionClipping;

        InternalAddon->Flags1A3.UpdateFlag((byte)(1 << 5), DisableClamping);

        if (IsOverlayAddon)
        {
            OpenWindowSoundEffectID                    = 0;
            InternalAddon->ShowSoundEffectId           = 0;
            InternalAddon->DisableFocusability         = true;
            InternalAddon->DisableFocusOnShow          = true;
            InternalAddon->DisableHideTransition       = true;
            InternalAddon->DisableShowHideSoundEffects = true;
            InternalAddon->IgnoreUIDisplayMode         = true;

            // Disable Controller Nav
            InternalAddon->Flags1A2.SetFlag((byte)0x2);

            // Enable ClickThrough
            InternalAddon->Flags1A3.SetFlag((byte)0x40);
        }
    }
}
