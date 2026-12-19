namespace lab5
{
    public interface IShop : IEnumerable<IItem>
    {
        void AddItem(IItem item);
        void AddItems(Stream stream);
        void ShowItems();
        void SortByManufacturer();
        void SortByModel();
        void SortByPrice();
    }
}
