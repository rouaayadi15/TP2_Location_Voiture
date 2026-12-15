using Location_Voiture.Models;
using Microsoft.EntityFrameworkCore;
namespace Location_Voiture.data
{
    /// <summary>
    /// Contexte de données principal de l'application.
    /// Il hérite de DbContext et gérera la session avec SQL Server.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<CategoryVoiture> CategoriesVoitures { get; set; }

        // Les entités (DbSet) seront ajoutées dans la Partie 2.
        public DbSet<Voiture> Voitures { get; set; }
    }
}
