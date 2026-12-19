using System.Xml.Serialization;

namespace lab5
{
    [Serializable]
    public abstract class ItemBase : IItem, ICloneable, IComparable
    {
        private string _manufacturer;
        private string _model;
        private decimal _price;

        [XmlAttribute("manufacturer")]
        public string Manufacturer
        {
            get { return _manufacturer; }
            set { _manufacturer = value; }
        }

        [XmlAttribute("model")]
        public string Model
        {
            get { return _model; }
            set { _model = value; }
        }

        [XmlElement("Price")]
        public decimal Price
        {
            get { return _price; }
            set { _price = value; }
        }

        protected ItemBase()
        {
            _manufacturer = string.Empty;
            _model = string.Empty;
        }

        protected ItemBase(string manufacturer, string model, decimal price)
        {
            _manufacturer = manufacturer;
            _model = model;
            _price = price;
        }

        public abstract string GetHeader();

        protected abstract string GetDescription();

        public sealed override string ToString()
        {
            return GetDescription();
        }

        public object Clone()
        {
            return MemberwiseClone();
        }

        public int CompareTo(object? obj)
        {
            if (obj is IItem item)
            {
                return Price.CompareTo(item.Price);
            }

            throw new ArgumentException("Объект не является товаром.", nameof(obj));
        }
    }
}
