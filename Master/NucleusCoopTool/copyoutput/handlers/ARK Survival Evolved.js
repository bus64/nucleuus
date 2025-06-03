// In Master/NucleusCoopTool/copyoutput/handlers/ARK Survival Evolved.js

// GUID, GameName, ExecutableName, SteamID, DirSymlinkExclusions, KillMutex, Description remain largely the same.
Game.GUID = "ARKSurvivalEvolved";
Game.GameName = "ARK: Survival Evolved";
Game.ExecutableName = "ShooterGame.exe";
Game.SteamID = "346110";
Game.DirSymlinkExclusions = ["ShooterGame/Saved", "ShooterGame\\Binaries\\ThirdParty\\BattlEye"];
Game.KillMutex = ["ARK: Survival Evolved", "Global\\{2F0C9A71-102F-4392-9955-BC517A4AEA1C}"];
// Description might be updated to reflect that some settings are now in a dedicated UI.
Game.Description = "Handler for ARK: Survival Evolved. Configure advanced/persistent settings via the 'ARK Settings' button in the game's context menu.";

// ProtoInput settings remain the same
Game.ProtoInput.InjectStartup = false;
Game.ProtoInput.InjectRuntime_RemoteLoadMethod = true;
Game.ProtoInput.HookFocus = true;
Game.ProtoInput.FocusHooks = true;
Game.ProtoInput.BlockRawInput = true;
Game.ProtoInput.SendFakeWindowFocusMessages = true;
Game.ProtoInput.SendFakeMouseSuccessMessages = true;


// Save Game Handling settings (UseNucleusEnvironment, UserProfileConfigPath, UserProfileSavePath) remain the same,
// as GenericGameHandler will use them in conjunction with any custom *install* path.
// The *CustomSaveGamePath* from ArkGameUserSettings would be used by GenericGameHandler if set, potentially overriding these.
Game.SavePath = "ARK/Saved/LocalProfiles";
Game.SavePathAlsoCopied = ["ARK/SavedArksLocal"];
Game.UseNucleusEnvironment = true;
Game.UserProfileConfigPath = "ShooterGame/Saved/Config/WindowsNoEditor";
Game.UserProfileSavePath = "ShooterGame/Saved/SavedArksLocal";

// Modify Game.OptionArray:
// - PersistentLaunchArguments is now handled by ArkSettingsForm.
// - DisableBattlEye is now handled by ArkSettingsForm & Game.FileOperations.
// - ForceNoSound is now handled by ArkSettingsForm (GenericGameHandler would need to implement the actual sound disabling).
// We keep session-specific launch arguments and server connect options.
Game.OptionArray = [
  {
    Name: "Session Launch Arguments",
    Description: "Additional command line arguments for THIS SESSION ONLY. Persistent arguments are set in ARK Settings. Example: -preventhibernation",
    Type: "string",
    Default: "" // Default to empty as base args come from persistent settings now
  },
  {
    Name: "Instance Audio",
    Description: "Manage audio for this instance. (Note: Actual audio muting is complex. 'Force No Sound' in ARK Settings is a global toggle).",
    Type: "dropdown",
    Options: ["Default", "Mute"],
    Default: "Default"
  },
  {
    Name: "Connect to Server IP",
    Description: "Specify a server IP and port for THIS SESSION. Example: 127.0.0.1:7777",
    Type: "string",
    Default: ""
  },
  {
    Name: "Connect to Server Password",
    Description: "Password for the server specified for THIS SESSION.",
    Type: "string",
    Default: ""
  },
  {
    Name: "Extra Performance Arguments (Session)",
    Description: "Appends more aggressive performance-enhancing launch arguments for THIS SESSION. Example: -d3d10 -sm4.",
    Type: "boolean",
    Default: false
  }
];

// Game.FileOperations for disabling cinematics remains the same.
// Its Condition will use Context.Options["Disable Startup Cinematics (BattlEye)"]
// IF that option is kept in the JS. If it's moved entirely to ArkGameUserSettings,
// then GenericGameHandler would need to make that boolean flag available to these conditions,
// or the conditions themselves would need to be removed if C# handles the FileOps directly based on ArkGameUserSettings.
// For now, assuming Disable Startup Cinematics is still a JS option that influences FileOperations.
// If 'DisableBattlEye' from C# settings is the master switch, then Game.FileOperations might not need Condition functions relying on JS Context.Options.
// Let's assume GenericGameHandler will handle the FileOperations based on ArkGameUserSettings.DisableBattlEye.
// So, the Condition in Game.FileOperations might no longer be needed if C# takes precedence.
// For simplicity in this step, we'll leave Game.FileOperations as they were, assuming C# doesn't override them yet.
// A more robust solution would be for C# to pass the DisableBattlEye flag to the JS context if FileOperations are to remain conditional here.
// UPDATE: To align with ArkGameUserSettings, we should remove the "Disable Startup Cinematics (BattlEye)" from JS options
// and assume C# `GenericGameHandler` will use `ArkGameUserSettings.DisableBattlEye` to control these FileOperations.
// Thus, the Condition functions in FileOperations should be removed or always return true if the operations are to be unconditionally
// defined here and rely on C# to gate them. Or, C# passes a flag like Context.DisableBattlEyeFromSettings.
// For now, to make this JS handler self-contained based on its *own* options if needed, or to be overridden by C#,
// let's keep one "Disable Startup Cinematics" option here for the FileOperations, but it can be ignored if C# settings are dominant.

// Re-adding a simplified option for cinematics if needed by JS, but C# settings should take precedence.
Game.OptionArray.push({
    Name: "Disable Startup Cinematics (Session Override)",
    Description: "Overrides cinematic disabling for THIS SESSION. Persistent setting is in ARK Settings. True = disable, False = enable for session.",
    Type: "dropdown", // Using dropdown to allow "Use C# Setting"
    Options: ["Use ARK Settings Default", "True (Disable)", "False (Enable)"],
    Default: "Use ARK Settings Default"
});


Game.FileOperations = [
  {
    Operation: "rename",
    File: "ShooterGame/Content/Movies/BattlEye.mp4",
    NewName: "ShooterGame/Content/Movies/BattlEye_disabled.mp4",
    Condition: function() {
        var sessionOverride = Context.Options["Disable Startup Cinematics (Session Override)"];
        if (sessionOverride == "True (Disable)") return true;
        if (sessionOverride == "False (Enable)") return false;
        // If "Use ARK Settings Default", rely on C# to have set a flag or handled it.
        // For safety, if no flag from C# is explicitly checked here, assume true if C# setting is true.
        // This part is tricky without knowing how C# communicates the persistent setting.
        // Let's assume for now if C# handles it, these operations are conditional on a flag C# might set in context, e.g. Context.ShouldDisableCinematics
        // If Context.ShouldDisableCinematics is not set, it defaults to true to be safe (as per original intent).
        return (typeof Context.ShouldDisableCinematics === 'undefined') ? true : Context.ShouldDisableCinematics;
    }
  },
  {
    Operation: "rename",
    File: "ShooterGame/Content/Movies/ShooterIntro_Sequence.mp4",
    NewName: "ShooterGame/Content/Movies/ShooterIntro_Sequence_disabled.mp4",
    Condition: function() {
        var sessionOverride = Context.Options["Disable Startup Cinematics (Session Override)"];
        if (sessionOverride == "True (Disable)") return true;
        if (sessionOverride == "False (Enable)") return false;
        return (typeof Context.ShouldDisableCinematics === 'undefined') ? true : Context.ShouldDisableCinematics;
    }
  }
];


Game.Play = function () {
  // Base launch arguments should now be pre-filled by GenericGameHandler
  // using ArkGameUserSettings.PersistentLaunchArguments.
  // Context.StartArguments will already contain those.
  // We append session-specific arguments.

  var sessionLaunchArgs = Context.Options["Session Launch Arguments"];
  if (sessionLaunchArgs && sessionLaunchArgs.trim() !== "") {
    Context.StartArguments += " " + sessionLaunchArgs.trim();
    Context.Log("Added session launch arguments: " + sessionLaunchArgs.trim());
  }

  if (Context.Options["Extra Performance Arguments (Session)"]) {
    Context.StartArguments += " -d3d10 -sm4 -NoVerifyGC";
    Context.Log("Extra Performance Arguments (Session) enabled.");
  }

  var serverIp = Context.Options["Connect to Server IP"];
  var serverPassword = Context.Options["Connect to Server Password"];

  if (serverIp && serverIp.trim() !== "") {
    var connectionString = serverIp.trim();
    if (serverPassword && serverPassword.trim() !== "") {
      connectionString += "?Password=" + serverPassword.trim();
    }
    Context.StartArguments += " +connect " + connectionString;
    Context.Log("Session attempting to connect to server: " + connectionString);
  }

  Context.Log("Final combined Launch Arguments: " + Context.StartArguments);

  var instanceAudio = Context.Options["Instance Audio"];
  if (instanceAudio == "Mute") {
    Context.Log("Instance Audio Mute selected for session (Note: actual muting implementation depends on C# GenericGameHandler capabilities or game config editing).");
    // If ArkGameUserSettings.ForceNoSound is true, GenericGameHandler should ideally handle global mute.
    // This session option could be for finer control if the global one isn't set.
  }

  // Handle cinematic disabling based on session override
  // This assumes GenericGameHandler might have already performed file operations based on ArkGameUserSettings.DisableBattlEye.
  // This JS logic for FileOperations is somewhat redundant if C# handles it, but provided for completeness of the JS options.
  // The Condition functions in Game.FileOperations will determine if renaming happens.
  // GenericGameHandler should ideally pass ArkGameUserSettings.DisableBattlEye as Context.ShouldDisableCinematics.
  var cinematicOverride = Context.Options["Disable Startup Cinematics (Session Override)"];
  if (cinematicOverride != "Use ARK Settings Default") {
      Context.Log("Cinematic disable override for session: " + cinematicOverride);
      // The FileOperations conditions will use this.
      // If C# has already renamed/restored files, these JS-driven operations might conflict or be redundant.
      // This highlights the need for clear precedence or communication between C# and JS settings.
  }


  Context.Log("Game.Play executed. Save/config path redirection by GenericGameHandler. Custom paths from ARK Settings UI should be in effect.");
};
