using Microsoft.EntityFrameworkCore;
using ExoApi.Models;

namespace ExoApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }


        public DbSet<Projeto> Projetos { get; set; }
    }
}