using FoodPlus.CustomTraits;
using System.Collections.Generic;
using CotlJsonModsLoader.CustomJsonElements;

namespace CotlJsonModsLoader.JsonObjects
{
    internal class JsonMod
    {
        public string id { get; set; }
        
        public string name { get; set; }
        public string version { get; set; }
        
        public List<JsonTrait> traits { get; set; }
        public List<JsonEvent> patches { get; set; }

        public void compute()
        {
            LogInfo("Registering '" + name + "' (" + version + ") mod");
            for (int i = 0; i < traits.Count; i++)
            {
                var trait = new CustomJsonTrait(traits[i]);
                Plugin.Traits.Add(traits[i].id, CustomTraitManager.Add(trait));
                Plugin.JsonTraits.Add(traits[i].id, trait);
            }

            for (int i = 0; i < patches.Count; i++)
            {
                var patch = new CustomJsonPatch(patches[i]);
                Plugin.JsonPatches.Add(patch);
            }

        }
    }
}
