using System.Collections;
using System.Runtime.Serialization;

namespace lab5
{
    [Serializable]
    public class Warehouse : IWarehouse, IList<IItem>, ISerializable
    {
        private const decimal HiddenPrice = 5000m;
        private const decimal PriceRatio = 0.5m;

        private List<StockRecord> _records = new List<StockRecord>();
        private int _lastNumber;

        public Warehouse()
        {
        }

        protected Warehouse(SerializationInfo info, StreamingContext context)
        {
            if (info == null)
            {
                throw new ArgumentNullException(nameof(info));
            }

            foreach (SerializationEntry entry in info)
            {
                if (entry.Value is IItem item)
                {
                    Accept(item);
                }
            }
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            if (info == null)
            {
                throw new ArgumentNullException(nameof(info));
            }

            int i = 0;
            foreach (StockRecord record in _records)
            {
                IItem item = record.Item;

                if (item.Price > HiddenPrice)
                {
                    continue;
                }

                IItem copy = (IItem)((ICloneable)item).Clone();
                copy.Price = Math.Round(copy.Price * PriceRatio, 2);

                info.AddValue("item" + i, copy);
                i++;
            }
        }

        public int Accept(IItem item)
        {
            _lastNumber++;
            StockRecord record = new StockRecord(_lastNumber, item);
            _records.Add(record);
            return record.InventoryNumber;
        }

        public IReadOnlyList<IItem> GetItems()
        {
            List<IItem> items = new List<IItem>();
            foreach (StockRecord record in _records)
            {
                items.Add(record.Item);
            }

            return items;
        }

        public int GetInventoryNumber(IItem item)
        {
            int index = IndexOf(item);
            if (index < 0)
            {
                throw new ArgumentException("Товар не числится на складе.", nameof(item));
            }

            return _records[index].InventoryNumber;
        }

        public IItem this[int index]
        {
            get { return _records[index].Item; }
            set { _records[index] = new StockRecord(_records[index].InventoryNumber, value); }
        }

        public int Count
        {
            get { return _records.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public void Add(IItem item)
        {
            Accept(item);
        }

        public void Clear()
        {
            _records.Clear();
        }

        public bool Contains(IItem item)
        {
            return IndexOf(item) >= 0;
        }

        public void CopyTo(IItem[] array, int arrayIndex)
        {
            for (int i = 0; i < _records.Count; i++)
            {
                array[arrayIndex + i] = _records[i].Item;
            }
        }

        public IEnumerator<IItem> GetEnumerator()
        {
            foreach (StockRecord record in _records)
            {
                yield return record.Item;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public int IndexOf(IItem item)
        {
            for (int i = 0; i < _records.Count; i++)
            {
                if (ReferenceEquals(_records[i].Item, item))
                {
                    return i;
                }
            }

            return -1;
        }

        public void Insert(int index, IItem item)
        {
            _lastNumber++;
            _records.Insert(index, new StockRecord(_lastNumber, item));
        }

        public bool Remove(IItem item)
        {
            int index = IndexOf(item);
            if (index < 0)
            {
                return false;
            }

            _records.RemoveAt(index);
            return true;
        }

        public void RemoveAt(int index)
        {
            _records.RemoveAt(index);
        }

        [Serializable]
        private class StockRecord
        {
            public int InventoryNumber { get; private set; }
            public IItem Item { get; private set; }

            public StockRecord(int inventoryNumber, IItem item)
            {
                InventoryNumber = inventoryNumber;
                Item = item;
            }
        }
    }
}
