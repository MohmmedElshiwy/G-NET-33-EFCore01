using G_NET_33_EFCore01.Models;
using Microsoft.EntityFrameworkCore;
namespace GNET33EFCore01;

internal class ApplicationDbContext : DbContext
{

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=G-NET-33-EFCore01;Trusted_Connection=True;TrustServerCertificate=True;");
    }
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Category> Categories { get; set; }
}
