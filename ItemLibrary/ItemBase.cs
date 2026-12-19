namespace ItemLibrary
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

    public class ItemBase
    {
        private string _manufacturer;
        private int _fanDiameterMm;
        private SocketType _compatibleSockets;
        private double _price;

        public string GetManufacturer() { return _manufacturer; }

        public void SetManufacturer(string value) { _manufacturer = value; }

        public int GetFanDiameterMm() { return _fanDiameterMm; }

        public void SetFanDiameterMm(int value) { _fanDiameterMm = value; }

        public SocketType GetCompatibleSockets() { return _compatibleSockets; }

        public void SetCompatibleSockets(SocketType value) { _compatibleSockets = value; }

        public double GetPrice() { return _price; }

        public void SetPrice(double value) { _price = value; }
    }
}