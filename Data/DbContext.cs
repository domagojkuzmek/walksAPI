using System.Security.Cryptography.X509Certificates;
using asp.net_api.Models.Domain;
using Microsoft.EntityFrameworkCore;
namespace asp.net_api.Data;

public class WalksDbContext : DbContext
{
    public WalksDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
    {
    }
    public DbSet<Difficullty> Difficulties { get; set; }
    public DbSet<Regions> Regions { get; set; }
    public DbSet<Walks> Walks { get; set; }

}