namespace CityWeather.Data
{
    public class DataInitializer
    {
        public static void InitializeDatabase()
        {
            // Ensure C:\\Data folder exists and copy db.mdf on first run
            var sourceFile = Path.Combine(AppContext.BaseDirectory, "Data", "db.mdf");
            var targetDir = @"C:\\Data";
            var targetFile = Path.Combine(targetDir, "db.mdf");

            if (!Directory.Exists(targetDir))
            {
                Directory.CreateDirectory(targetDir);
            }

            if (System.IO.File.Exists(sourceFile) && !System.IO.File.Exists(targetFile))
            {
                System.IO.File.Copy(sourceFile, targetFile);
            }
        }
    }
}
