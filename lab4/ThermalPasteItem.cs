namespace lab4
{
    public class ThermalPasteItem : ItemBase
    {
        public double WeightGrams { get; set; }
        public double ThermalConductivity { get; set; }

        public ThermalPasteItem(
            string manufacturer,
            string model,
            double weightGrams,
            double thermalConductivity,
            decimal price)
            : base(manufacturer, model, price)
        {
            WeightGrams = weightGrams;
            ThermalConductivity = thermalConductivity;
        }

        public override string GetHeader()
        {
            return string.Format(
                "| {0,-14} | {1,-25} | {2,10} | {3,16} | {4,11} |",
                "Производитель", "Модель", "Вес (г)", "Теплопроводность", "Цена (руб.)");
        }

        protected override string GetDescription()
        {
            return string.Format(
                "| {0,-14} | {1,-25} | {2,10:F1} | {3,16:F1} | {4,11:F2} |",
                Manufacturer,
                Model,
                WeightGrams,
                ThermalConductivity,
                Price);
        }
    }
}
