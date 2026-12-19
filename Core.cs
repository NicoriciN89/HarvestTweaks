using MelonLoader;
using System;
using System.Runtime.CompilerServices;

[assembly: MelonInfo(typeof(HarvestTweaks.Core), "Harvest Tweaks", HarvestTweaks.Core.Version, "NnicolaeN")]
[assembly: MelonGame("Hinterland", "TheLongDark")]
[assembly: MelonColor(255, 100, 220, 100)]
[assembly: MelonOptionalDependencies("ModSettings")]

namespace HarvestTweaks
{
    public sealed class Core : MelonMod
    {
        public const string Version = "1.1.0";
        internal static MelonLogger.Instance Log;

        public override void OnInitializeMelon()
        {
            Log = LoggerInstance;
            // ModSettings is optional: without it this call fails as its types cannot be loaded.
            try
            {
                RegisterMenu();
            }
            catch (Exception ex) when (ex is System.IO.FileNotFoundException or TypeLoadException)
            {
                Log.Warning("ModSettings is not installed, so there is no settings menu. Settings are read from Mods/HarvestTweaks.json.");
                Config.LoadFile();
            }
            Log.Msg($"Harvest Tweaks v{Version} loaded. Hours: {Config.Current.Describe()}");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RegisterMenu() => ModMenu.Register();
    }
}
