using Microsoft.EntityFrameworkCore;
using OrderingService.Entities;

namespace OrderingService.Data;


public class OrderingDbContext : DbContext
{
    public OrderingDbContext(DbContextOptions<OrderingDbContext> options) : base(options)
    {
        Database.Migrate();
    }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<ShipToAddress> ShipToAddresses { get; set; }
    public DbSet<Order> Orders { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //{
    //    base.OnConfiguring(optionsBuilder);
    //    optionsBuilder.UseSqlServer(@"Server=POOJA\SQLEXPRESS;Database=OrgEFDb_Microservice2;
    //        Trusted_Connection=True;Encrypt=False");
    //}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>()
            .HasKey(c => c.CustomerId);

        modelBuilder.Entity<ShipToAddress>()
            .HasKey(a => a.Aid);

        modelBuilder.Entity<Order>()
            .HasKey(o => o.OrderId);

        modelBuilder.Entity<Customer>()
            .HasMany(c => c.ShipToAddresses)
            .WithOne(a => a.CustomerNav)
            .HasForeignKey(a => a.CustomerId);

        modelBuilder.Entity<ShipToAddress>()
            .HasMany(a => a.Orders)
            .WithOne(o => o.ShipToAddressNav)
            .HasForeignKey(o => o.Aid);

        // Seed Customers
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, Name = "Ali", ContactInformation = "ali@example.com" },
            new Customer { CustomerId = 2, Name = "Sara", ContactInformation = "sara@example.com" },
            new Customer { CustomerId = 3, Name = "John", ContactInformation = "john@example.com" },
            new Customer { CustomerId = 4, Name = "Ayesha", ContactInformation = "ayesha@example.com" },
            new Customer { CustomerId = 5, Name = "David", ContactInformation = "david@example.com" }
        );

        // Seed ShipToAddresses (2 per customer = 10)
        modelBuilder.Entity<ShipToAddress>().HasData(
            new ShipToAddress { Aid = 1, Address = "Hyderabad - A", CustomerId = 1 },
            new ShipToAddress { Aid = 2, Address = "Hyderabad - B", CustomerId = 1 },
            new ShipToAddress { Aid = 3, Address = "Mumbai - A", CustomerId = 2 },
            new ShipToAddress { Aid = 4, Address = "Mumbai - B", CustomerId = 2 },
            new ShipToAddress { Aid = 5, Address = "Delhi - A", CustomerId = 3 },
            new ShipToAddress { Aid = 6, Address = "Delhi - B", CustomerId = 3 },
            new ShipToAddress { Aid = 7, Address = "Chennai - A", CustomerId = 4 },
            new ShipToAddress { Aid = 8, Address = "Chennai - B", CustomerId = 4 },
            new ShipToAddress { Aid = 9, Address = "Bangalore - A", CustomerId = 5 },
            new ShipToAddress { Aid = 10, Address = "Bangalore - B", CustomerId = 5 }
        );

        // Seed Orders (2 per address = 20)
        modelBuilder.Entity<Order>().HasData(
            new Order { OrderId = 1, Aid = 1, Tid = 1 },
            new Order { OrderId = 2, Aid = 1, Tid = 1 },
            new Order { OrderId = 3, Aid = 2, Tid = 1 },
            new Order { OrderId = 4, Aid = 2, Tid = 1 },
            new Order { OrderId = 5, Aid = 3, Tid = 1 },
            new Order { OrderId = 6, Aid = 3, Tid = 1 },
            new Order { OrderId = 7, Aid = 4, Tid = 1 },
            new Order { OrderId = 8, Aid = 4, Tid = 1 },
            new Order { OrderId = 9, Aid = 5, Tid = 1 },
            new Order { OrderId = 10, Aid = 5, Tid = 2 },
            new Order { OrderId = 11, Aid = 6, Tid = 2 },
            new Order { OrderId = 12, Aid = 6, Tid = 2 },
            new Order { OrderId = 13, Aid = 7, Tid = 2 },
            new Order { OrderId = 14, Aid = 7, Tid = 2 },
            new Order { OrderId = 15, Aid = 8, Tid = 3 },
            new Order { OrderId = 16, Aid = 8, Tid = 3 },
            new Order { OrderId = 17, Aid = 9, Tid = 3 },
            new Order { OrderId = 18, Aid = 9, Tid = 3 },
            new Order { OrderId = 19, Aid = 10, Tid = 1 },
            new Order { OrderId = 20, Aid = 10, Tid = 1 }
        );
    }


}