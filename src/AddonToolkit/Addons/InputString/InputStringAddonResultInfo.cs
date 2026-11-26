using Lumina.Text.ReadOnly;

namespace AddonToolkit.Addons.InputString;

public record InputStringAddonResultInfo
(
    InputStringAddonResult Result,
    ReadOnlySeString       Value
);
