using System.Collections.Generic;

public class TechTreeProgress
{
    private readonly HashSet<TechTreeItemDefinition> unlockedItems = new();

    public bool IsUnlocked(TechTreeItemDefinition item)
    {
        return unlockedItems.Contains(item);
    }

    public TechTreeItemState GetState(TechTreeItemDefinition item)
    {
        if (IsUnlocked(item))
            return TechTreeItemState.Unlocked;

        foreach (var prerequisite in item.Prerequisites)
        {
            if (!IsUnlocked(prerequisite))
                return TechTreeItemState.Locked;
        }

        return TechTreeItemState.Available;
    }

    public bool UnlockItem(TechTreeItemDefinition item)
    {
        if (unlockedItems.Contains(item))
            return false;

        unlockedItems.Add(item);

        return true;
    }
}

public enum TechTreeItemState
{
    Locked,
    Available,
    Unlocked
}