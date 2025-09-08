using System.IO;
using Newtonsoft.Json;
using CotlJsonModsLoader.JsonObjects;
using System.Collections.Generic;
using CotlJsonModsLoader.CustomJsonElements;

namespace CotlJsonModsLoader
{
    [BepInPlugin(PluginGuid, PluginName, PluginVer)]
    [BepInDependency("io.github.xhayper.COTL_API")]
    [HarmonyPatch]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "Pebloop.cotl.COTL_json_mods_loader";
        public const string PluginName = "COTL json mods loader";
        public const string PluginVer = "1.0.0";

        internal static ManualLogSource Log;
        internal readonly static Harmony Harmony = new(PluginGuid);

        internal static string PluginPath;

        internal static Dictionary<string, FollowerTrait.TraitType> Traits = new Dictionary<string, FollowerTrait.TraitType>();
        internal static Dictionary<string, CustomJsonTrait>  JsonTraits = new Dictionary<string, CustomJsonTrait>();
        internal static List<CustomJsonPatch> JsonPatches = new List<CustomJsonPatch>();

        private void Awake()
        {
            Log = Logger;
            PluginPath = Path.GetDirectoryName(Info.Location);
            if (Directory.Exists(Path.Combine(PluginPath, "Mods"))) {
                string[] mods = Directory.GetFiles(Path.Combine(PluginPath, "Mods"));
                foreach (string mod in mods)
                {
                    string content = File.ReadAllText(mod);
                    if (content != null)
                    {
                        // read json into object
                        JsonMod jsonMod = JsonConvert.DeserializeObject<JsonMod>(content);
                        jsonMod.compute();
                    }

                }

            }
        }

        private void OnEnable()
        {
            Harmony.PatchAll();
            LogInfo($"Loaded {PluginName}!");
        }

        private void OnDisable()
        {
            Harmony.UnpatchSelf();
            LogInfo($"Unloaded {PluginName}!");
        }
    }
}