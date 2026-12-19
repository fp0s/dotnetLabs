using System.Globalization;

namespace lab5
{
    public sealed class WorkFolder
    {
        public string RootPath { get; private set; }
        public string DbPath { get; private set; }
        public bool DbWasCreated { get; private set; }

        private WorkFolder(string rootPath, string dbPath, bool dbWasCreated)
        {
            RootPath = rootPath;
            DbPath = dbPath;
            DbWasCreated = dbWasCreated;
        }

        public static WorkFolder Prepare(string baseFolder, DateTime date)
        {
            string name = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "_Lab5v01";
            string root = Path.Combine(baseFolder, name);

            Directory.CreateDirectory(root);
            Clear(root);

            string db = Path.Combine(root, "db");
            bool created = !Directory.Exists(db);
            if (created)
            {
                Directory.CreateDirectory(db);
            }

            return new WorkFolder(root, db, created);
        }

        public string FileInRoot(string fileName)
        {
            return Path.Combine(RootPath, fileName);
        }

        private static void Clear(string root)
        {
            foreach (string file in Directory.GetFiles(root))
            {
                File.Delete(file);
            }

            foreach (string directory in Directory.GetDirectories(root))
            {
                if (Path.GetFileName(directory).ToLower() != "db")
                {
                    Directory.Delete(directory, true);
                }
            }
        }
    }
}
