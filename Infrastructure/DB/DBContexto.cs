using Microsoft.EntityFrameworkCore;
using DesafioEstacionamento.Domains.Entities;

namespace DesafioEstacionamento.Infrastructure.DB
{
    public interface IDBContexto
    {
        DbSet<Administrador> Administradores { get; set; }
        int SaveChanges();
    }

    public class DBContexto : DbContext, IDBContexto
    {
        private readonly IConfiguration _configuration;
        
        public DBContexto(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        
        public DbSet<Administrador> Administradores { get; set; } = default!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration.GetConnectionString("mysql");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
                }
            }
        }
    }
}