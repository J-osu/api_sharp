using Products;
using ApiSharp.Models;
using Microsoft.AspNetCore.Mvc;

var builder= WebApplication.CreateBuilder(args);
var app= builder.Build();

List<Product> inventario = new List<Product>
{
    new Product { Id = 1, Name = "Estantería A1", Cod_SKU = "ST-001", Stock = 50, StockMin = 10 },
    new Product { Id = 2, Name = "Estantería A2", Cod_SKU = "ST-002", Stock = 20, StockMin = 5 }
};

app.MapGet("/inventario", () => inventario);

app.MapPost("/pedido", ([FromBody] OrderRequest order) =>
{
    var product= inventario.FirstOrDefault(p=> p.Cod_SKU== order.Sku);
    
    if(product== null) return Results.NotFound("Producto no encontrado.");
    if(product.Stock < order.Cantidad) return Results.BadRequest("Stock insuficiente.");

    product.Stock -= order.Cantidad;
    return Results.Ok(new { Message = "Pedido realizado con éxito.", Producto = product.Name, Cantidad = order.Cantidad, StockRestante = product.Stock });
});

app.Run();