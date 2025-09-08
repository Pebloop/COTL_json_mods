namespace CotlJsonModsLoader.JsonObjects;

public class JsonEvent
{
    public string trigger {  get; set; }
    public string[] conditions { get; set; }
    public JsonAction[] actions { get; set; }

    public enum Trigger
    {
        BUILD_COMPLETE,
        ALWAYS,
        NEVER
    }

    public enum Condition
    {
        NONE
    }

    public enum Action
    {
        VOMIT,
        MAKE_OLD,
        DIE,
        LEVEL_DOWN,
        ADD_TRAIT,
        NONE
    }

    public class Act
    {
        public Action action { get; set; }
        public string param { get; set; } = null;
    }
    
    public Trigger GetTrigger()
    {
        switch (trigger)
        {
            case "BUILD_COMPLETE":
                return Trigger.BUILD_COMPLETE;
            default:
                return Trigger.NEVER;
        }
    }

    public Action GetAction(string action)
    {
        switch (action)
        {
            case "VOMIT":
                return Action.VOMIT;
            case "MAKE_OLD":
                return Action.MAKE_OLD;
            case "DIE":
                return Action.DIE;
            case "LEVEL_DOWN":
                return Action.LEVEL_DOWN;
            case "ADD_TRAIT":
                return Action.ADD_TRAIT;
            default:
                return Action.NONE;
        }
    }

    public Act[] GetActions()
    {
        Act[] actionsList = new Act[actions.Length];
        for  (int i = 0; i < actionsList.Length; i++)
        {
            Act newAct = new Act();
            newAct.action = GetAction(actions[i].action);
            newAct.param = actions[i].param;
            actionsList[i] = newAct;
        }
        return actionsList;
    }

    public Condition GetCondition(string condition)
    {
        switch (condition)
        {
            default:
                return Condition.NONE;
        }
    }

    public Condition[] GetConditions()
    {
        Condition[] conditionsList = new Condition[conditions.Length];
        for (int i = 0; i < conditionsList.Length; i++)
        {
            conditionsList[i] = GetCondition(conditions[i]);
        }
        return conditionsList;
    }
}