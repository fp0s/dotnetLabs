using System.Xml.Serialization;

namespace lab5
{
    [XmlRoot("Inventory")]
    public class ShopInventory
    {
        [XmlAttribute("date", DataType = "date")]
        public DateTime Date { get; set; }

        [XmlArray("Items")]
        [XmlArrayItem("Cooler", typeof(CoolerItem))]
        [XmlArrayItem("ThermalPaste", typeof(ThermalPasteItem))]
        public ItemBase[] Items { get; set; }

        public ShopInventory()
        {
            Items = new ItemBase[0];
        }

        public static ShopInventory Create(IShop shop)
        {
            List<ItemBase> items = new List<ItemBase>();
            foreach (IItem item in shop)
            {
                items.Add((ItemBase)item);
            }

            return new ShopInventory
            {
                Date = DateTime.Now,
                Items = items.ToArray()
            };
        }

        public void Save(string path)
        {
            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                new XmlSerializer(typeof(ShopInventory)).Serialize(stream, this);
            }
        }

        public static ShopInventory Load(string path)
        {
            using (FileStream stream = File.OpenRead(path))
            {
                return (ShopInventory)new XmlSerializer(typeof(ShopInventory)).Deserialize(stream);
            }
        }
    }
}
