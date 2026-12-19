namespace lab4
{
    public interface IShop : IEnumerable<IItem>
    {
        void AddItem(IItem item);
        void ShowItems();
        void SortByManufacturer();
        void SortByModel();
        void SortByPrice();
    }
}
