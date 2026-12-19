using MelonLoader.Utils;
using System;
using System.IO;
using System.Text.Json;

namespace HarvestTweaks
{
    /// <summary>
    /// The settings in effect, in hours. The defaults are the vanilla times. Does not depend on ModSettings, which is optional.
    /// Field names are the keys of the player's HarvestTweaks.json: renaming one resets that setting.
    /// </summary>
    public sealed class Config
    {
        internal const float MinHours = 1f / 60f;

        internal static readonly Config Defaults = new();
        internal static Config Current = new();

        public float branchTime = 0.17f;
        public float bushTime = 0.33f;
        public float bigBushTime = 0.6f;
        public float limbATime = 1.5f; // A is cedar, B is fir
        public float limbBTime = 1.5f;
        public float limbABigTime = 2f;
        public float limbBBigTime = 2f;

        internal string Describe() => FormattableString.Invariant(
            $"branch {branchTime:0.00}, bush {bushTime:0.00}, big bush {bigBushTime:0.00}, cedar limb {limbATime:0.00}, fir limb {limbBTime:0.00}, big cedar limb {limbABigTime:0.00}, big fir limb {limbBBigTime:0.00}");

        /// <summary>Reads the file that ModSettings would use, or creates it, so it can be edited by hand.</summary>
        internal static void LoadFile()
        {
            string path = Path.Combine(MelonEnvironment.ModsDirectory, "HarvestTweaks.json");
            var options = new JsonSerializerOptions { IncludeFields = true, WriteIndented = true };
            try
            {
                if (File.Exists(path))
                    Current = JsonSerializer.Deserialize<Config>(File.ReadAllText(path), options) ?? new();
                // Also adds the settings that a file from an older version does not have.
                File.WriteAllText(path, JsonSerializer.Serialize(Current, options));
            }
            catch (Exception ex)
            {
                Core.Log.Warning($"Could not read {path}, using the defaults: {ex.Message}");
            }
        }
    }
}
