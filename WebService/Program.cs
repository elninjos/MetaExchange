using Console.Domain.Services;
using Console.Infrastructure.FileReaders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<BestOrderProvider>(sp => {
    var fileReader = new ExchangeFileReader(@"C:\Projects\MetaExchange\Console\Resources\order_books_data.json");
    var exchanges = fileReader.LoadExchanges(2, 5000).ToList();
    
    return new BestOrderProvider(exchanges);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();