public abstract class Item
{
    public ItemData ItemData { get; private set; }

    public Item(ItemData itemData)
    {
        ItemData = itemData;
    }

    public abstract bool Use();

    public override bool Equals(object obj)
    {
        return obj is Item item && ItemData == item.ItemData;
    }

    public override int GetHashCode()
    {
        return ItemData != null ? ItemData.GetHashCode() : 0;
    }

    public static bool operator ==(Item a, Item b)
    {
        if (ReferenceEquals(a, b))
            return true;
        if (a is null || b is null)
            return false;
        return a.Equals(b);
    }

    public static bool operator !=(Item a, Item b)
    {
        return !(a == b);
    }
}
