using System.Xml.Serialization;

namespace lab5
{
    [Flags]
    public enum SocketType
    {
        None = 0,
        AM5 = 1 << 0,
        AM4 = 1 << 1,
        AM3Plus = 1 << 2,
        LGA1851 = 1 << 3,
        LGA1700 = 1 << 4,
        LGA1200 = 1 << 5,
        LGA1151v2 = 1 << 6,
        LGA1151 = 1 << 7
    }

    [Serializable]
    public class CoolerItem : ItemBase
    {
        [XmlElement("FanDiameterMm")]
        public int FanDiameterMm { get; set; }

        [XmlElement("NoiseLevelDb")]
        public double NoiseLevelDb { get; set; }

        [XmlElement("Socket")]
        public SocketType CompatibleSockets { get; set; }

        public CoolerItem()
        {
        }

        public CoolerItem(
            string manufacturer,
            string model,
            SocketType compatibleSockets,
            int fanDiameterMm,
            double noiseLevelDb,
            decimal price)
            : base(manufacturer, model, price)
        {
            CompatibleSockets = compatibleSockets;
            FanDiameterMm = fanDiameterMm;
            NoiseLevelDb = noiseLevelDb;
        }

        public override string GetHeader()
        {
            return string.Format(
                "| {0,-14} | {1,-25} | {2,-64} | {3,-25} | {4,-31} | {5,11} |",
                "Производитель", "Модель", "Совместимость", "Размеры вентилятора (мм.)", "Максимальный уровень шума (дб.)", "Цена (руб.)");
        }

        protected override string GetDescription()
        {
            return string.Format(
                "| {0,-14} | {1,-25} | {2,-64} | {3,-25} | {4,-31} | {5,11:F2} |",
                Manufacturer,
                Model,
                CompatibleSockets,
                FanDiameterMm,
                NoiseLevelDb,
                Price);
        }
    }
}
