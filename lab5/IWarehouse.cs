namespace lab5
{
    public interface IWarehouse
    {
        int Accept(IItem item);
        IReadOnlyList<IItem> GetItems();
        int GetInventoryNumber(IItem item);
    }
}
