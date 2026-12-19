namespace lab2
{
    public class Shop
    {
        private List<Item> _items;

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

        public void SortByManufacturer()
        {
            new ManufacturerSorter().Sort(_items);
        }

        public void SortByModel()
        {
            new ModelSorter().Sort(_items);
        }

        public void SortBySockets()
        {
            new SocketSorter().Sort(_items);
        }

        public void SortByFanDiameter()
        {
            new FanDiameterSorter().Sort(_items);
        }

        public void SortByNoiseLevel()
        {
            new NoiseLevelSorter().Sort(_items);
        }

        public void SortByPrice()
        {
            new PriceSorter().Sort(_items);
        }

        private abstract class Sorter
        {
            public abstract int Compare(Item X, Item Y);

            public virtual void Sort(List<Item> list)
            {
                list.Sort(Compare);
            }
        }

        private class ManufacturerSorter : Sorter
        {
            public override int Compare(Item X, Item Y)
            {
                return string.Compare(X.GetManufacturer(), Y.GetManufacturer());
            }
        }

        private class ModelSorter : Sorter
        {
            public override int Compare(Item X, Item Y)
            {
                return string.Compare(X.GetModel(), Y.GetModel());
            }
        }

        private class SocketSorter : Sorter
        {
            public override int Compare(Item X, Item Y)
            {
                return ((int)X.GetCompatibleSockets()).CompareTo((int)Y.GetCompatibleSockets());
            }
        }

        private class FanDiameterSorter : Sorter
        {
            public override int Compare(Item X, Item Y)
            {
                return X.GetFanDiameterMm().CompareTo(Y.GetFanDiameterMm());
            }

            // bubble
            public override void Sort(List<Item> list)
            {
                for (int i = 0; i < list.Count - 1; i++)
                {
                    for (int j = 0; j < list.Count - i - 1; j++)
                    {
                        if (Compare(list[j], list[j + 1]) > 0)
                        {
                            (list[j], list[j + 1]) = (list[j + 1], list[j]);
                        }
                    }
                }
            }
        }

        private class NoiseLevelSorter : Sorter
        {
            public override int Compare(Item X, Item Y)
            {
                return X.GetNoiseLevelDb().CompareTo(Y.GetNoiseLevelDb());
            }

            // insertion
            public override void Sort(List<Item> list)
            {
                for (int i = 1; i < list.Count; i++)
                {
                    Item key = list[i];
                    int j = i - 1;

                    while (j >= 0 && Compare(list[j], key) > 0)
                    {
                        list[j + 1] = list[j];
                        j--;
                    }

                    list[j + 1] = key;
                }
            }
        }

        private class PriceSorter : Sorter
        {
            public override int Compare(Item X, Item Y)
            {
                return X.GetPrice().CompareTo(Y.GetPrice());
            }

            // shaker
            public override void Sort(List<Item> list)
            {
                bool swapped = true;
                int start = 0;
                int end = list.Count - 1;

                while (swapped)
                {
                    swapped = false;

                    for (int i = start; i < end; i++)
                    {
                        if (Compare(list[i], list[i + 1]) > 0)
                        {
                            (list[i], list[i + 1]) = (list[i + 1], list[i]);
                            swapped = true;
                        }
                    }

                    if (!swapped)
                    {
                        break;
                    }

                    swapped = false;
                    end--;

                    for (int i = end - 1; i >= start; i--)
                    {
                        if (Compare(list[i], list[i + 1]) > 0)
                        {
                            (list[i], list[i + 1]) = (list[i + 1], list[i]);
                            swapped = true;
                        }
                    }

                    start++;
                }
            }
        }
    }
}
