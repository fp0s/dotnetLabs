namespace lab3
{
    public class Shop
    {
        private List<Item> _items;

        public delegate int Compare(Item a, Item b);
        public delegate void Finished(Shop sender);

        public event Finished FinishedEvent;

        public Shop()
        {
            _items = new List<Item>();
        }

        public void AddItems(List<Item> items)
        {
            _items.AddRange(items);
        }

        public void ShowItems()
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("Магазин пуст");
                return;
            }

            Console.WriteLine(CreateSeparator());
            Console.WriteLine(
                "| {0,-14} | {1,-25} | {2,-64} | {3,-25} | {4,-31} | {5,11} |",
                "Производитель", "Модель", "Совместимость", "Размеры вентилятора (мм.)", "Максимальный уровень шума (дб.)", "Цена (руб.)");
            Console.WriteLine(CreateSeparator());

            foreach (var item in _items)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine(CreateSeparator());

        }

        private static string CreateSeparator()
        {
            return string.Format(
                "+{0}+{1}+{2}+{3}+{4}+{5}+",
                new string('-', 16),
                new string('-', 27),
                new string('-', 66),
                new string('-', 27),
                new string('-', 33),
                new string('-', 13));
        }

        public void Sort(Compare compare)
        {
            for (int i = 0; i < _items.Count - 1; i++)
            {
                for (int j = 0; j < _items.Count - i - 1; j++)
                {
                    if (compare(_items[j], _items[j + 1]) > 0)
                    {
                        (_items[j], _items[j + 1]) = (_items[j + 1], _items[j]);
                    }
                }

                Thread.Sleep(100);
            }

            FinishedEvent?.Invoke(this);
        }

        public static int CompareByManufacturer(Item a, Item b)
        {
            return string.Compare(a.GetManufacturer(), b.GetManufacturer());
        }

        public static int CompareByModel(Item a, Item b)
        {
            return string.Compare(a.GetModel(), b.GetModel());
        }

        public static int CompareBySockets(Item a, Item b)
        {
            return ((int)a.GetCompatibleSockets()).CompareTo((int)b.GetCompatibleSockets());
        }

        public static int CompareByFanDiameter(Item a, Item b)
        {
            return a.GetFanDiameterMm().CompareTo(b.GetFanDiameterMm());
        }

        public static int CompareByNoiseLevel(Item a, Item b)
        {
            return a.GetNoiseLevelDb().CompareTo(b.GetNoiseLevelDb());
        }

        public static int CompareByPrice(Item a, Item b)
        { 
            return a.GetPrice().CompareTo(b.GetPrice());
        }

        public void SortAsync(Compare compare)
        {
            Task.Run(() => Sort(compare));
        }
    }
}
