using Microsoft.EntityFrameworkCore;
using OrderingService.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<OrderingDbContext>(opt => opt.UseSqlServer(@"Server=POOJA\SQLEXPRESS;Database=OrgEFDb_Microservice2;
            Trusted_Connection=True;Encrypt=False"));

//builder.Services.AddHttpClient(); // Here we need to give base address wherever there is a specific call

//Centralized HttpClient configuration for Inventory Service
builder.Services.AddHttpClient(
    "InventoryService", Client =>
    {
        //Client.BaseAddress = new Uri("http://localhost:5086"); // Base address of Inventory Service
        Client.BaseAddress = new Uri("http://localhost:5001");
        Client.Timeout = TimeSpan.FromSeconds(30); // Within 30 seconds the response should be received else return timeout
        Client.DefaultRequestHeaders.Add("Accept", "application/json");
    }
    );

var app = builder.Build();
app.MapControllers();
app.Run();
