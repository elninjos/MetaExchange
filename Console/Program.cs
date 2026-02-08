using Console.Infrastructure.FileReaders;

var filePath = Path.Combine(AppContext.BaseDirectory, "Resources", "order_books_data.json");
var fileReader = new OrderBookFileReader(filePath);

var orderBooks = fileReader.LoadData();
System.Console.WriteLine($"Loaded {orderBooks.Count} order books.");

