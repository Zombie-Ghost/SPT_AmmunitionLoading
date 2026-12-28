using System.ComponentModel;

namespace AmmunitionLoading.Models;

public enum QuickLoadMode
{
    [Description("Highest Penetration Available")]
    HighestPenetration,

    [Description("Last Bullet in Magazine")]
    LastBulletMagazine,

    [Description("Last Used Magazine Preset")]
    LastMagazinePreset,
}
