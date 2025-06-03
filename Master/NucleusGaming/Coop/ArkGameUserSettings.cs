// In Master/NucleusGaming/Coop/ArkGameUserSettings.cs
using System;
using System.IO; // Required for Path

namespace Nucleus.Gaming.Coop
{
    [Serializable] // To indicate it can be serialized, e.g., to JSON
    public class ArkGameUserSettings
    {
        public string CustomGameInstallDirectory { get; set; } = string.Empty;
        public string CustomModDirectory { get; set; } = string.Empty;
        public string CustomSaveGamePath { get; set; } = string.Empty; // Advanced users only; usually let Nucleus handle saves.
        public string PersistentLaunchArguments { get; set; } = string.Empty;
        public bool DisableBattlEye { get; set; } = false; // Example hard setting
        public bool ForceNoSound { get; set; } = false;   // Example hard setting

        // Placeholder for potential mod bug related settings
        public string ModNamesManifestPath { get; set; } = string.Empty;

        public ArkGameUserSettings()
        {
            // Initialize with defaults or load from a default template if necessary
        }
    }
}
