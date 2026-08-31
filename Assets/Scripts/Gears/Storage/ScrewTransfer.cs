public static class ScrewTransfer
{
    public static bool Transfer(IScrewStorage from, IScrewStorage to, int amount)
    {
        if (from == null || to == null)
            return false;

        int removed = from.Remove(amount);

        if (removed == 0)
            return false;

        to.Add(removed);

        return true;
    }
}