using InventoryService.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Data;
public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
    {
        Database.Migrate();
    }

    public DbSet<Plant> Plants { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Toy> Toys { get; set; }


    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    base.OnConfiguring(optionsBuilder);
    //    optionsBuilder.UseSqlServer(@"Server=POOJA\SQLEXPRESS;Database=OrgEFDb_Microservices;
    //        Trusted_Connection=True;Encrypt=False");
    //}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Plant>()
            .HasKey(p => p.Pid);

        modelBuilder.Entity<Category>()
            .HasKey(c => c.Cid);

        modelBuilder.Entity<Toy>()
            .HasKey(t => t.Tid);

        modelBuilder.Entity<Plant>()
            .HasMany(p => p.Categories)
            .WithOne(c => c.PlantNav)
            .HasForeignKey(c => c.Pid);

        modelBuilder.Entity<Category>()
            .HasMany(c => c.Toys)
            .WithOne(t => t.CategoryNav)
            .HasForeignKey(t => t.Cid);

        // Seed data
        modelBuilder.Entity<Plant>().HasData(
            new Plant { Pid = 1, Location = "Hyderabad" },
            new Plant { Pid = 2, Location = "Bangalore" }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Cid = 1, CName = "Soft Toys", Pid = 1 },
            new Category { Cid = 2, CName = "Educational", Pid = 1 },
            new Category { Cid = 3, CName = "Outdoor", Pid = 2 }
        );

        modelBuilder.Entity<Toy>().HasData(
            new Toy { Tid = 1, TName = "Teddy Bear", Quantity = 100, PricePerUnit = 299.99, Cid = 1 },
            new Toy { Tid = 2, TName = "Puzzle", Quantity = 150, PricePerUnit = 199.50, Cid = 2 },
            new Toy { Tid = 3, TName = "Frisbee", Quantity = 80, PricePerUnit = 149.00, Cid = 3 }
        );
    }
}
