using ModSettings;
using System.Reflection;

namespace HarvestTweaks
{
    // Everything that needs ModSettings is in this file. Core only touches it when ModSettings is installed.
    internal static class ModMenu
    {
        internal static HarvestSettings Instance;

        internal static void Register()
        {
            Instance = new HarvestSettings();
            Instance.AddToModSettings("Harvest Tweaks", MenuType.Both);
            Instance.Publish();
        }
    }

    // Same fields as Config, see Publish().
    internal class HarvestSettings : JsonModSettings
    {
        [Section("HT.SEC_BRANCHES", Localize = true)]

        [Name("HT.BRANCH", Localize = true)]
        [Description("HT.DESC_BRANCH", Localize = true)]
        [Slider(0f, 2f, 201, NumberFormat = "{0:0.00} h")]
        public float branchTime = Config.Defaults.branchTime;

        [Name("HT.BUSH", Localize = true)]
        [Description("HT.DESC_BUSH", Localize = true)]
        [Slider(0f, 2f, 201, NumberFormat = "{0:0.00} h")]
        public float bushTime = Config.Defaults.bushTime;

        [Name("HT.BIG_BUSH", Localize = true)]
        [Description("HT.DESC_BIG_BUSH", Localize = true)]
        [Slider(0f, 2f, 201, NumberFormat = "{0:0.00} h")]
        public float bigBushTime = Config.Defaults.bigBushTime;

        [Section("HT.SEC_LIMBS", Localize = true)]

        [Name("HT.LIMB_A", Localize = true)]
        [Description("HT.DESC_LIMB", Localize = true)]
        [Slider(0f, 6f, 121, NumberFormat = "{0:0.00} h")]
        public float limbATime = Config.Defaults.limbATime;

        [Name("HT.LIMB_B", Localize = true)]
        [Description("HT.DESC_LIMB", Localize = true)]
        [Slider(0f, 6f, 121, NumberFormat = "{0:0.00} h")]
        public float limbBTime = Config.Defaults.limbBTime;

        [Name("HT.LIMB_A_BIG", Localize = true)]
        [Description("HT.DESC_LIMB_BIG", Localize = true)]
        [Slider(0f, 6f, 121, NumberFormat = "{0:0.00} h")]
        public float limbABigTime = Config.Defaults.limbABigTime;

        [Name("HT.LIMB_B_BIG", Localize = true)]
        [Description("HT.DESC_LIMB_BIG", Localize = true)]
        [Slider(0f, 6f, 121, NumberFormat = "{0:0.00} h")]
        public float limbBBigTime = Config.Defaults.limbBBigTime;

        protected override void OnConfirm()
        {
            base.OnConfirm();
            Publish();
            Core.Log.Msg($"Settings saved. Hours: {Config.Current.Describe()}");
        }

        /// <summary>Puts the confirmed values into effect.</summary>
        internal void Publish()
        {
            var config = new Config();
            foreach (FieldInfo field in typeof(Config).GetFields(BindingFlags.Public | BindingFlags.Instance))
                field.SetValue(config, GetType().GetField(field.Name).GetValue(this));
            Config.Current = config;
        }
    }
}
