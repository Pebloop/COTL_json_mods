using System.Collections;
using System.Linq;
using CotlJsonModsLoader.JsonObjects;

namespace CotlJsonModsLoader.CustomJsonElements;

[HarmonyPatch]
public class CustomJsonPatch
{
    private JsonEvent jsonEvent = null;

    public CustomJsonPatch(JsonEvent jsonEvent)
    {
        this.jsonEvent = jsonEvent;
    }

    private static FollowerTrait.TraitType GetFollowerTraitSpecial(string id)
    {
        if (id == "RANDOM")
        {
            int random = Random.Range(1, 82 + Plugin.Traits.Count);
            if (random < 82)
                return (FollowerTrait.TraitType)random;
            return Plugin.Traits.ElementAt(random - 81).Value;
        }
        return FollowerTrait.TraitType.None;
    }
    
    private static FollowerTrait.TraitType GetFollowerTrait(string id)
    {
        return id switch
        {
            "NATURALLY_SKEPTICAL" => FollowerTrait.TraitType.NaturallySkeptical,
            "NATURALLY_OBEDIENT" => FollowerTrait.TraitType.NaturallyObedient,
            "DESENSITISED_TO_DEATH" => FollowerTrait.TraitType.DesensitisedToDeath,
            "FEAR_OF_DEATH" => FollowerTrait.TraitType.FearOfDeath,
            "CANNIBAL" => FollowerTrait.TraitType.Cannibal,
            "GRASS_EATER" => FollowerTrait.TraitType.GrassEater,
            "DISCIPLINARIAN" => FollowerTrait.TraitType.Disciplinarian,
            "LIBERTARIAN" => FollowerTrait.TraitType.Libertarian,
            "SACRIFICE_ENTHUSIAST" => FollowerTrait.TraitType.SacrificeEnthusiast,
            "AGAINST_SACRIFICE" => FollowerTrait.TraitType.AgainstSacrifice,
            "FAITHFUL" => FollowerTrait.TraitType.Faithful,
            "FAITHLESS" => FollowerTrait.TraitType.Faithless,
            "FEAR_OF_SICK_PEOPLE" => FollowerTrait.TraitType.FearOfSickPeople,
            "LOVE_OF_SICK_PEOPLE" => FollowerTrait.TraitType.LoveOfSickPeople,
            "SICKLY" => FollowerTrait.TraitType.Sickly,
            "IRON_STOMACH" => FollowerTrait.TraitType.IronStomach,
            "ZEALOUS" => FollowerTrait.TraitType.Zealous,
            "MATERIALISTIC" => FollowerTrait.TraitType.Materialistic,
            "FALSE_IDOLS" => FollowerTrait.TraitType.FalseIdols,
            "CYNICAL" => FollowerTrait.TraitType.Cynical,
            "GULLIBLE" => FollowerTrait.TraitType.Gullible,
            "GERMOPHOBE" => FollowerTrait.TraitType.Germophobe,
            "COPROPHILIAC" => FollowerTrait.TraitType.Coprophiliac,
            "INDUSTRIOUS" => FollowerTrait.TraitType.Industrious,
            "LAZY" => FollowerTrait.TraitType.Lazy,
            "SERMON_ENTHUSIAST" => FollowerTrait.TraitType.SermonEnthusiast,
            "CONSTRUCTION_ENTHUSIAST" => FollowerTrait.TraitType.ConstructionEnthusiast,
            "MUSHROOM_ENCOURAGED" => FollowerTrait.TraitType.MushroomEncouraged,
            "MUSHROOM_BANNED" => FollowerTrait.TraitType.MushroomBanned,
            "LOVE_ELDERLY" => FollowerTrait.TraitType.LoveElderly,
            "HATE_ELDERLY" => FollowerTrait.TraitType.HateElderly,
            "IMMORTAL" => FollowerTrait.TraitType.Immortal,
            "DONT_STARVE" => FollowerTrait.TraitType.DontStarve,
            "EX_CULT_LEADER" => FollowerTrait.TraitType.ExCultLeader,
            "DISCIPLE" => FollowerTrait.TraitType.Disciple,
            "BASTARD" => FollowerTrait.TraitType.Bastard,
            "SCARED" => FollowerTrait.TraitType.Scared,
            "ARGUMENTATIVE" => FollowerTrait.TraitType.Argumentative,
            "ROYAL_POOPER" => FollowerTrait.TraitType.RoyalPooper,
            "TERRIFIED" => FollowerTrait.TraitType.Terrified,
            "CELIBATE" => FollowerTrait.TraitType.Celibate,
            "LUSTFUL" => FollowerTrait.TraitType.Lustful,
            "FASHIONABLE" => FollowerTrait.TraitType.Fashionable,
            "DOCTRINAL_EXTREMIST" => FollowerTrait.TraitType.DoctrinalExtremist,
            "VIOLENT_EXTREMIST" => FollowerTrait.TraitType.ViolentExtremist,
            "FERTILITY" => FollowerTrait.TraitType.Fertility,
            "ALLEGIANCE" => FollowerTrait.TraitType.Allegiance,
            "HEDONISM" => FollowerTrait.TraitType.Hedonism,
            "ASCETICISM" => FollowerTrait.TraitType.Asceticism,
            "VIRTUOUS" => FollowerTrait.TraitType.Virtuous,
            "UNREPENTANT" => FollowerTrait.TraitType.Unrepentant,
            "SNORER" => FollowerTrait.TraitType.Snorer,
            "PURE_BLOOD_1" => FollowerTrait.TraitType.PureBlood_1,
            "PURE_BLOOD_2" => FollowerTrait.TraitType.PureBlood_2,
            "PURE_BLOOD_3" => FollowerTrait.TraitType.PureBlood_3,
            "PURE_BLOOD" => FollowerTrait.TraitType.PureBlood,
            "CHOSEN_ONE" => FollowerTrait.TraitType.ChosenOne,
            "UNLAWFUL" => FollowerTrait.TraitType.Unlawful,
            "INSOMNIAC" => FollowerTrait.TraitType.Insomniac,
            "POET" => FollowerTrait.TraitType.Poet,
            "CRIMINAL_SCARRED" => FollowerTrait.TraitType.CriminalScarred,
            "CRIMINAL_REFORMED" => FollowerTrait.TraitType.CriminalReformed,
            "CRIMINAL_HARDENED" => FollowerTrait.TraitType.CriminalHardened,
            "CRIMINAL_EVANGELIZING" => FollowerTrait.TraitType.CriminalEvangelizing,
            "MISSIONARY_INSPIRED" => FollowerTrait.TraitType.MissionaryInspired,
            "MISSIONARY_EXCITED" => FollowerTrait.TraitType.MissionaryExcited,
            "MISSIONARY_TERRIFIED" => FollowerTrait.TraitType.MissionaryTerrified,
            "DROWSY" => FollowerTrait.TraitType.Drowsy,
            "PETTABLE" => FollowerTrait.TraitType.Pettable,
            "MARRIED_HAPPILY" => FollowerTrait.TraitType.MarriedHappily,
            "MARRIED_UNHAPPILY" => FollowerTrait.TraitType.MarriedUnhappily,
            "ZOMBIE" => FollowerTrait.TraitType.Zombie,
            "PROUD_PARENT" => FollowerTrait.TraitType.ProudParent,
            "OVERWORKED_PARENT" => FollowerTrait.TraitType.OverworkedParent,
            "MARRIED_JEALOUS" => FollowerTrait.TraitType.MarriedJealous,
            "MARRIED_DEVOTED" => FollowerTrait.TraitType.MarriedDevoted,
            "MARRIED_MURDEROUSLY_JEALOUS" => FollowerTrait.TraitType.MarriedMurderouslyJealous,
            "EXISTENTIAL_DREAD" => FollowerTrait.TraitType.ExistentialDread,
            "POLYAMORY" => FollowerTrait.TraitType.Polyamory,
            "SPY" => FollowerTrait.TraitType.Spy,
            "BISHOP_OF_CULT" => FollowerTrait.TraitType.BishopOfCult,
            _ => FollowerTrait.TraitType.None
        };
    }

        private static void DoAction(Follower follower, JsonEvent.Act action)
        {
            switch (action.action)
            {
                case JsonEvent.Action.VOMIT:
                    follower.Brain.HardSwapToTask(new FollowerTask_Vomit());
                    break;
                case JsonEvent.Action.MAKE_OLD:
                    follower.Brain.MakeOld();
                    break;
                case JsonEvent.Action.DIE:
                    follower.Brain.Die(NotificationCentre.NotificationType.Died);
                    break;
                case JsonEvent.Action.LEVEL_DOWN:
                    follower.Brain.LevelDown();
                    break;
                case JsonEvent.Action.ADD_TRAIT:
                    FollowerTrait.TraitType trait = GetFollowerTraitSpecial(action.param);
                    if (trait ==  FollowerTrait.TraitType.None)
                        trait = GetFollowerTrait(action.param);
                    if (trait == FollowerTrait.TraitType.None)
                        trait = Plugin.Traits[action.param];
                    follower.Brain.AddTrait(trait, false);
                    break;
            }
        }

        static IEnumerator DoActionsCoroutine(Follower follower, JsonEvent.Act[] actions)
        {
            for (int i  = 0; i < actions.Length; i++)
            {
                yield return (object) new WaitForSeconds(0.1f);
                DoAction(follower, actions[i]);
            }
        }

        private static  void DoActions(Follower follower, JsonEvent.Act[] actions)
        {
            follower.StartCoroutine(DoActionsCoroutine(follower, actions));
        }

    [HarmonyPatch(typeof(FollowerTask_Build), nameof(FollowerTask_Build.OnBuildComplete))]
    [HarmonyPrefix]
    private static bool FollowerTask_Build_OnBuildComplete(
        ref FollowerTask_Build __instance)
    {
        var effect = CustomJsonTrait.GetTraitEffect(__instance.follower, JsonEvent.Trigger.BUILD_COMPLETE);
        if (effect != null)
        {
            DoActions(__instance.follower, effect.GetActions());
        }

        for (int i = 0; i < Plugin.JsonPatches.Count; i++)
        {
            CustomJsonPatch patch = Plugin.JsonPatches[i];
            if (patch.jsonEvent.GetTrigger() == JsonEvent.Trigger.BUILD_COMPLETE)
            {
                DoActions(__instance.follower, patch.jsonEvent.GetActions());
            }
        }

        return true;
    }
}