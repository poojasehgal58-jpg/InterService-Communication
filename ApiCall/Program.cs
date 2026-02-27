// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System.Net.Http.Json;

HttpClient client = new HttpClient(){ BaseAddress = new Uri("http://localhost:5086/")};
var toys = await client.GetFromJsonAsync<List<Toy>>("api/toys");

foreach (var item in toys)
{
    Console.WriteLine($"Toy ID: {item.Tid}, " +
        $"Name: {item.TName}, " +
        $"Price: {item.Price}, " +
        $"Stock: {item.Stock}," +
        $" Category ID: {item.Cid}");

}

public class Toy
{
    public int Tid { get; set; }
    public string? TName { get; set; }
    public decimal? Price { get; set; }
    public int? Stock { get; set; }
    public int? Cid { get; set; }
}