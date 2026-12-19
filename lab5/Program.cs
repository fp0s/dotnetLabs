using System.Runtime.Serialization.Formatters.Soap;

namespace lab5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            WorkFolder folder = WorkFolder.Prepare(appData, DateTime.Now);
            Console.WriteLine("Рабочая папка: " + folder.RootPath);

            IWarehouse warehouse1 = new Warehouse();
            IWarehouse warehouse2 = new Warehouse();
            IShop shop = new Shop();

            if (folder.DbWasCreated)
            {
                ItemStorage.Seed(CreateItems(), folder.DbPath);
                Console.WriteLine("Папка db создана и заполнена файлами товаров.");
            }
            else
            {
                Console.WriteLine("Папка db уже существует — берём товары из неё.");
            }

            Console.WriteLine();
            Console.WriteLine("Загрузка db\\*.bin:");
            ItemStorage.LoadBinary(folder.DbPath, warehouse1);
            Console.WriteLine("Загрузка db\\*.xml:");
            ItemStorage.LoadSoap(folder.DbPath, warehouse2);

            PrintWarehouse("Склад 1 (из *.bin)", warehouse1);
            PrintWarehouse("Склад 2 (из *.xml)", warehouse2);

            foreach (IWarehouse warehouse in new[] { warehouse1, warehouse2 })
            {
                using (MemoryStream stream = ItemStorage.ToStream(warehouse.GetItems()))
                {
                    shop.AddItems(stream);
                }
            }

            Console.WriteLine("=== Магазин (товары с двух складов), по цене ===");
            shop.SortByPrice();
            shop.ShowItems();

            string inventoryPath = folder.FileInRoot("inventory.xml");
            ShopInventory inventory = ShopInventory.Create(shop);
            inventory.Save(inventoryPath);
            Console.WriteLine("Инвентаризация сохранена: " + inventoryPath);

            ShopInventory loaded = ShopInventory.Load(inventoryPath);
            Console.WriteLine("Восстановлено из inventory.xml: {0} товаров, расхождения: {1}",
                loaded.Items.Length, CountDifferences(shop, loaded));
            Console.WriteLine();

            string officialPath = folder.FileInRoot("official.xml");
            SoapFormatter soap = new SoapFormatter();

            using (FileStream stream = new FileStream(officialPath, FileMode.Create))
            {
                soap.Serialize(stream, warehouse1);
            }

            IWarehouse warehouse3;
            using (FileStream stream = File.OpenRead(officialPath))
            {
                warehouse3 = (IWarehouse)soap.Deserialize(stream);
            }

            Console.WriteLine("official.xml сохранён: " + officialPath);
            PrintWarehouse("Склад 1 (настоящий, не изменился)", warehouse1);
            PrintWarehouse("Склад 3 (из official.xml: дорогое скрыто, цены занижены)", warehouse3);

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static int CountDifferences(IShop shop, ShopInventory inventory)
        {
            List<IItem> original = new List<IItem>();
            foreach (IItem item in shop)
            {
                original.Add(item);
            }

            int differences = Math.Abs(original.Count - inventory.Items.Length);
            int count = Math.Min(original.Count, inventory.Items.Length);

            for (int i = 0; i < count; i++)
            {
                if (original[i].ToString() != inventory.Items[i].ToString())
                {
                    differences++;
                }
            }

            return differences;
        }

        static void PrintWarehouse(string title, IWarehouse warehouse)
        {
            Console.WriteLine();
            Console.WriteLine("=== {0}: {1} шт. ===", title, warehouse.GetItems().Count);
            foreach (IItem item in warehouse.GetItems())
            {
                Console.WriteLine("№{0,3}: {1}", warehouse.GetInventoryNumber(item), item);
            }

            Console.WriteLine();
        }

        static List<IItem> CreateItems()
        {
            return new List<IItem>
            {
                new CoolerItem(
                    "Scythe",
                    "Mugen 6",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.88,
                    4899),

                new CoolerItem(
                    "Scythe",
                    "Kotetsu Mark 4",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.88,
                    3399),

                new CoolerItem(
                    "Scythe",
                    "MAGOROKU",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.88,
                    4399),

                new CoolerItem(
                    "Thermalright",
                    "Burst Assassin 120",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    25.6,
                    2299),

                new CoolerItem(
                    "Thermalright",
                    "AXP-90 X47 Black",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    92,
                    22.4,
                    2950),

                new CoolerItem(
                    "Thermalright",
                    "Frost Tower 140",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    140,
                    36.25,
                    6499),

                new CoolerItem(
                    "be quiet!",
                    "SHADOW ROCK 3",
                    SocketType.AM4 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    24.4,
                    7399),

                new CoolerItem(
                    "ARCTIC COOLING",
                    "Freezer 7 X CO",
                    SocketType.AM3Plus | SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 |
                    SocketType.LGA1200 | SocketType.LGA1700 | SocketType.LGA1851,
                    92,
                    26,
                    2530),

                new CoolerItem(
                    "Cooler Master",
                    "Hyper 212",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    32.8,
                    1950),

                new CoolerItem(
                    "MSI",
                    "Mag Corefrozr AA13",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    30.11,
                    1850),

                new CoolerItem(
                    "Thermaltake",
                    "Astria 600",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.8,
                    5710),

                new CoolerItem(
                    "MONTECH",
                    "NX400",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    34.17,
                    1950),

                new CoolerItem(
                    "JONSBO",
                    "HX5230",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700,
                    120,
                    25.2,
                    4900),

                new CoolerItem(
                    "JONSBO",
                    "CR-3000",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700,
                    120,
                    32,
                    4960),

                new CoolerItem(
                    "JONSBO",
                    "CR 1400 Evo",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700,
                    92,
                    33.85,
                    1510),

                new ThermalPasteItem("Arctic", "MX-4", 4.0, 8.5, 450)
            };
        }
    }
}
