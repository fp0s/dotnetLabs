using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization.Formatters.Soap;

namespace lab5
{
    public static class ItemStorage
    {
        public static void Seed(IList<IItem> items, string dbPath)
        {
            BinaryFormatter binary = new BinaryFormatter();
            SoapFormatter soap = new SoapFormatter();
            int half = items.Count / 2;

            for (int i = 0; i < items.Count; i++)
            {
                bool isBinary = i < half;
                string fileName = string.Format("item{0:D3}{1}", i + 1, isBinary ? ".bin" : ".xml");

                using (FileStream stream = new FileStream(Path.Combine(dbPath, fileName), FileMode.Create))
                {
                    if (isBinary)
                    {
                        binary.Serialize(stream, items[i]);
                    }
                    else
                    {
                        soap.Serialize(stream, items[i]);
                    }
                }
            }

            File.WriteAllText(Path.Combine(dbPath, "broken.bin"), "это не сериализованный объект");
        }

        public static void LoadBinary(string dbPath, IWarehouse warehouse)
        {
            Load(dbPath, "*.bin", new BinaryFormatter(), warehouse);
        }

        public static void LoadSoap(string dbPath, IWarehouse warehouse)
        {
            Load(dbPath, "*.xml", new SoapFormatter(), warehouse);
        }

        public static MemoryStream ToStream(IEnumerable<IItem> items)
        {
            MemoryStream stream = new MemoryStream();
            BinaryFormatter formatter = new BinaryFormatter();

            foreach (IItem item in items)
            {
                formatter.Serialize(stream, item);
            }

            stream.Position = 0;
            return stream;
        }

        private static void Load(string dbPath, string mask, IFormatter formatter, IWarehouse warehouse)
        {
            string[] files = Directory.GetFiles(dbPath, mask);
            Array.Sort(files);

            foreach (string file in files)
            {
                try
                {
                    using (FileStream stream = File.OpenRead(file))
                    {
                        warehouse.Accept((IItem)formatter.Deserialize(stream));
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("  Файл {0} пропущен: {1}", Path.GetFileName(file), ex.GetType().Name);
                }
            }
        }
    }
}
