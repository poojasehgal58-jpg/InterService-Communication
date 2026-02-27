using InventoryService.Data;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// After creating database for the first time , we inject sql connection string here
builder.Services.AddDbContext<InventoryDbContext>(opt => opt.UseSqlServer(@"Server=POOJA\SQLEXPRESS;Database=OrgEFDb_Microservices;
            Trusted_Connection=True;Encrypt=False"));

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
var app = builder.Build();

app.MapControllers();



app.Run();
