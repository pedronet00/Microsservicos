using Microsoft.EntityFrameworkCore;
using Pedidos.Application.External;
using Pedidos.Crosscutting;
using Pedidos.Infrastructure.Context;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("PedidosConnection")
    )
);

builder.Services.AddInfrastructure();

builder.Services.AddHttpClient<IProdutosHttpClient, ProdutosHttpClient>(client =>
{
    client.BaseAddress = new Uri("http://produtos-api:8080");
});


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
