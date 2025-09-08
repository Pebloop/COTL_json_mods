

using System.Collections;
using System.Collections.Generic;
using CotlJsonModsLoader.JsonObjects;
using FoodPlus.CustomTraits;
using System.Linq;
using DG.Tweening.Plugins.Core.PathCore;

namespace CotlJsonModsLoader.CustomJsonElements
{
    [HarmonyPatch]
    internal class CustomJsonTrait : CustomTrait
    {
        private JsonTrait jsonTrait = null;

        public CustomJsonTrait(JsonTrait trait) {
            this.jsonTrait = trait;
        }

        private TraitFlags getTrait()
        {
            switch (jsonTrait.flag)
            {
                case "STARTING":
                    return TraitFlags.STARTING_TRAIT;
                case "RARE_STARTING":
                    return TraitFlags.RARE_STARTING_TRAIT;
                case "SIN":
                    return TraitFlags.SIN_TRAIT;
                case "SINGLE":
                    return TraitFlags.SINGLE_TRAIT;
                case "FAITHFUL":
                    return TraitFlags.FAITHFUL_TRAIT;
                case "EXCLUDE_FROM_MATING":
                    return TraitFlags.EXCLUDE_FROM_MATING;
                case "PURE_BLOOD":
                    return TraitFlags.PURE_BLOOD_TRAIT;
                case "REQUIRES_ONBOARDING":
                    return TraitFlags.REQUIRES_ONBOARDING_COMPLETE;
                default: return TraitFlags.NONE;
            }
        }

        public override string InternalName => jsonTrait.id;

        public override string LocalizedTitle()
        {
            return jsonTrait.name;
        }

        public override string LocalizedDescription()
        {
            return jsonTrait.description;
        }

        public override Sprite Icon => TextureHelper.CreateSpriteFromPath(System.IO.Path.Combine(Plugin.PluginPath, "Assets", jsonTrait.id + ".png"));

        public override bool Positive => jsonTrait.isPositive;

        public override TraitFlags TraitFlags => getTrait();

        public static JsonEvent GetTraitEffect(Follower follower, JsonEvent.Trigger trigger)
        {
            List<FollowerTrait.TraitType> followerTraits = follower.Brain.Info.Traits;
            for (int i = 0; i < Plugin.Traits.Values.Count; i++)
            {
                FollowerTrait.TraitType  traitType = Plugin.Traits.ElementAt(i).Value;
                string traitKey = Plugin.Traits.ElementAt(i).Key;
                if (followerTraits.Contains(traitType))
                {
                    CustomJsonTrait cjt = Plugin.JsonTraits[traitKey];
                    for (int j = 0; j < cjt.jsonTrait.traitEffects.Length; j++)
                    {
                        if (cjt.jsonTrait.traitEffects[j].GetTrigger() == trigger)
                            return cjt.jsonTrait.traitEffects[j];
                    }
                }
            }
            return null;
        }
    }
}
