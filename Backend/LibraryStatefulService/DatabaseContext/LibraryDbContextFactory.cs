using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Fabric;
using System.Xml.Linq;

namespace LibraryStatefulService.DatabaseContext
{
    public class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>
    {
        public LibraryDbContext CreateDbContext(string[] args)
        {
            var settingsPath = Path.Combine(Directory.GetCurrentDirectory(), "PackageRoot", "Config", "Settings.xml");

            if (!File.Exists(settingsPath))
            {
                throw new FileNotFoundException($"Nije pronađen Settings.xml na putanji: {settingsPath}");
            }

            var doc = XDocument.Load(settingsPath);

            if(doc == null)
            {
                throw new InvalidOperationException($"Ne mogu da učitam Settings.xml sa putanje: {settingsPath}");

            }
            var section = doc.Root?
                .Elements()
                .FirstOrDefault(e => e.Name.LocalName == "Section" &&
                                     string.Equals((string?)e.Attribute("Name"), "MyConfigSection", StringComparison.OrdinalIgnoreCase));
           
            if (section == null)
            {
                throw new InvalidOperationException($"Sekcija 'MyConfigSection' nije pronađena u {settingsPath}");
            }

            var parameter = section.Elements()
                .FirstOrDefault(e => e.Name.LocalName == "Parameter" &&
                                     string.Equals((string?)e.Attribute("Name"), "sqlconnectionstring", StringComparison.OrdinalIgnoreCase));

            var connectionString = (string?)parameter?.Attribute("Value");

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Parametar 'sqlconnectionstring' nije pronađen ili je prazan u Settings.xml.");
            }

            var optionsBuilder = new DbContextOptionsBuilder<LibraryDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new LibraryDbContext(optionsBuilder.Options);
        }
    }
}
