using Microsoft.EntityFrameworkCore;

namespace ConsultorioAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Models.Paciente> Pacientes { get; set; }
    }
    
}