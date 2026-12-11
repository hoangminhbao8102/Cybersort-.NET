using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore.Data;

namespace ShoeStore.Pages;

public class HomeModel(ProductStore store) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    [BindProperty(SupportsGet = true)] public string? Brand { get; set; }
    public List<Product> Items { get; private set; } = [];
    public List<string> Brands { get; private set; } = [];

    public void OnGet()
    {
        var all = store.All();
        Brands = all.Select(x => x.Brand).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x).ToList();
        Items = all.Where(x => (string.IsNullOrEmpty(Brand) || x.Brand.Equals(Brand, StringComparison.OrdinalIgnoreCase))
            && x.Name.Contains(Q?.Trim() ?? "", StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
