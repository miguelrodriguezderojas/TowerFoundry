public static class ScrewTransfer
{
    public static int Transfer(IScrewStorage from, IScrewStorage to, int amount)
    {
        if (from == null || to == null)
            return 0;

        int removed = from.Remove(amount);

        int added = to.Add(removed);

        if (added < removed)
        {
            from.Add(removed - added);
        }

        return added;
    }
}