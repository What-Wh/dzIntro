using dzIntro.Entities;
using Microsoft.EntityFrameworkCore;

namespace dzIntro
{
    public class AddDbContext : DbContext
    {
        public DbSet<GameModel> Games { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = @"Server=localhost\MSSQLSERVER01;Database=dzIntro;Trusted_Connection=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(connectionString);
            base.OnConfiguring(optionsBuilder);
        }
    }
}
