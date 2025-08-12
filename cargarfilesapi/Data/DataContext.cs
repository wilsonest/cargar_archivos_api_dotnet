using cargarfilesapi.Models;
using Microsoft.EntityFrameworkCore;

namespace cargarfilesapi.Data
{
    public class DataContext: DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Images> Images { get; set; }

        public DbSet<Products> Products { get; set; }

        public DbSet<Users> Users { get; set; }
        public DbSet<Rol> Roles{ get; set; }
    }
}
