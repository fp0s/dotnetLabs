using ItemLibrary;

namespace lab2
{
    public class Item : ItemBase
    {
        private string _model;
        private double _noiseLevelDb;

        public Item(string manufacturer, string model, SocketType compatibleSockets, int fanDiameterMm, double noiseLebelDb, double price)
        {
            SetManufacturer(manufacturer);
            SetModel(model);
            SetCompatibleSockets(compatibleSockets);
            SetFanDiameterMm(fanDiameterMm);
            SetNoiseLevelDb(noiseLebelDb);
            SetPrice(price * 16 / 10);
        }

        public string GetModel() { return _model; }

        public void SetModel(string value) { _model = value; }

        public double GetNoiseLevelDb() { return _noiseLevelDb; }

        public void SetNoiseLevelDb(double value) { _noiseLevelDb = value; }

        public override string ToString()
        {
            return string.Format(
                "| {0,-14} | {1,-25} | {2,-64} | {3,-25} | {4,-31} | {5,11:F2} |",
                GetManufacturer(),
                GetModel(),
                GetCompatibleSockets(),
                GetFanDiameterMm(),
                GetNoiseLevelDb(),
                GetPrice()
            );
        }
    }
}
