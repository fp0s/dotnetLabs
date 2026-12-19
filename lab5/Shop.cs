using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;

namespace lab5
{
    [Serializable]
    public class Shop : IShop
    {
        private List<IItem> _items = new List<IItem>();

        public void AddItem(IItem item)
        {
            _items.Add(item);
        }

        public void AddItems(Stream stream)
        {
            BinaryFormatter formatter = new BinaryFormatter();
            while (stream.Position < stream.Length)
            {
                _items.Add((IItem)formatter.Deserialize(stream));
            }
        }

        public void ShowItems()
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("Магазин пуст");
                return;
            }

            List<string> headers = new List<string>();
            foreach (IItem item in _items)
            {
                if (!headers.Contains(item.GetHeader()))
                {
                    headers.Add(item.GetHeader());
                }
            }

            foreach (string header in headers)
            {
                Console.WriteLine(header);
                foreach (IItem item in _items)
                {
                    if (item.GetHeader() == header)
                    {
                        Console.WriteLine(item);
                    }
                }

                Console.WriteLine();
            }
        }

        public void SortByManufacturer()
        {
            new ManufacturerSorter().Sort(_items);
        }

        public void SortByModel()
        {
            new ModelSorter().Sort(_items);
        }

        public void SortByPrice()
        {
            new PriceSorter().Sort(_items);
        }

        public IEnumerator<IItem> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private abstract class Sorter
        {
            public abstract int Compare(IItem x, IItem y);

            public virtual void Sort(List<IItem> list)
            {
                list.Sort(Compare);
            }
        }

        private class ManufacturerSorter : Sorter
        {
            public override int Compare(IItem x, IItem y)
            {
                return string.Compare(x.Manufacturer, y.Manufacturer);
            }
        }

        private class ModelSorter : Sorter
        {
            public override int Compare(IItem x, IItem y)
            {
                return string.Compare(x.Model, y.Model);
            }
        }

        private class PriceSorter : Sorter
        {
            public override int Compare(IItem x, IItem y)
            {
                return x.Price.CompareTo(y.Price);
            }

            // shaker
            public override void Sort(List<IItem> list)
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
