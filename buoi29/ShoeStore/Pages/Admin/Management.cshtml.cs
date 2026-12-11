using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore.Data;

namespace ShoeStore.Pages.Admin;

public class ManagementModel(ProductStore store) : PageModel
{
    [BindProperty(SupportsGet = true)] public string? Q { get; set; }
    [BindProperty(SupportsGet = true)] public int P { get; set; } = 1;
    public List<Product> Items { get; private set; } = [];
    public int PageCount { get; private set; }

    public void OnGet()
    {
        const int size = 5;
        var matches = store.All().Where(x => x.Name.Contains(Q?.Trim() ?? "", StringComparison.OrdinalIgnoreCase)).OrderBy(x => x.Id).ToList();
        PageCount = Math.Max(1, (matches.Count + size - 1) / size);
        P = Math.Clamp(P, 1, PageCount);
        Items = matches.Skip((P - 1) * size).Take(size).ToList();
    }

    public IActionResult OnPostDelete(int id)
    {
        store.Delete(id);
        return RedirectToPage(new { q = Q, p = P });
    }
}
