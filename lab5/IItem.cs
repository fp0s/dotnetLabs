namespace lab5
{
    public interface IItem
    {
        string Manufacturer { get; set; }
        string Model { get; set; }
        decimal Price { get; set; }

        string GetHeader();
    }
}
