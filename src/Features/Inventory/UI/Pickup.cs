namespace Resanagia;

internal sealed partial class Adventure
{
    // The same list is shared by the four ground filters. Identity survives sorting.
    List<Item>? markedPickups;

    static bool IsPickupMark(Keys key, bool shift) =>
        key == Keys.Multiply || (key | (shift ? Keys.Shift : Keys.None)) == CharacterKey('*', Keys.Shift | Keys.D8);

    bool PickupKey(Keys key, bool shift)
    {
        if (markedPickups == null) return false;
        if (IsPickupMark(key, shift))
        {
            if (rows[cursor] is { IsPickup: true, Choose: not null, SortItem: { } item })
            {
                if (!markedPickups.Remove(item)) markedPickups.Add(item);
                MenuSignal();
            }
            return true;
        }
        if (key != Keys.Enter || markedPickups.Count == 0) return false;
        MenuSignal();
        PreparePickups(markedPickups.ToArray(), ResumeItemMenu());
        return true;
    }

    void PreparePickups(Item[] items, Action cancel)
    {
        // Ask for all quantities before spending a turn. Esc returns to the marked list.
        var amounts = new int[items.Length];
        void Next(int index)
        {
            while (index < items.Length)
            {
                var item = items[index];
                int count = item.Kind == Kind.Gold && !Markets.Unpaid(item)
                    ? item.Coins : Society.GroundStack(g, item).Count();
                if (count > 1)
                {
                    int slot = index;
                    GroundAmount(item, true, count, n => { amounts[slot] = n; Next(slot + 1); }, cancel);
                    return;
                }
                amounts[index++] = count;
            }

            // Each stack is an ordinary action. A previous turn can change the next target.
            for (int i = 0; i < items.Length; ++i)
            {
                var item = items[i];
                if (!AtFeet(item) || !g.Ground.Contains(item)) break;
                if (!Act(() => Society.Pickup(g, item, amounts[i]))) break;
            }
        }
        Next(0);
    }
}
