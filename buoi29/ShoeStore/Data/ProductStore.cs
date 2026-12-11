using System.Text.Json;

namespace ShoeStore.Data;

public sealed class ProductStore(IWebHostEnvironment env)
{
    private readonly string path = Path.Combine(env.ContentRootPath, "Data", "products.json");
    private readonly object gate = new();
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    private List<Product> Read() =>
        JsonSerializer.Deserialize<List<Product>>(File.ReadAllText(path)) ?? throw new InvalidDataException();

    public List<Product> All()
    {
        lock (gate) return Read();
    }

    private void Write(List<Product> items)
    {
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(items, Json));
        File.Move(temp, path, true);
    }

    public string? Save(Product product)
    {
        lock (gate)
        {
            var items = Read();
            var index = items.FindIndex(p => p.Id == product.Id);
            if (product.Id != 0 && index < 0) return "Sản phẩm đã bị xóa.";
            if (items.Any(p => p.Id != product.Id && p.Alias == product.Alias))
                return "Alias đã được sử dụng.";
            if (index < 0)
            {
                product.Id = items.Select(p => p.Id).DefaultIfEmpty().Max() + 1;
                items.Add(product);
            }
            else items[index] = product;
            Write(items);
            return null;
        }
    }

    public void Delete(int id)
    {
        lock (gate)
        {
            var items = Read();
            if (items.RemoveAll(p => p.Id == id) > 0) Write(items);
        }
    }
}
