using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ShoeStore.Data;

namespace ShoeStore.Pages.Admin;

public class EditorModel(ProductStore store) : PageModel
{
    [BindProperty]
    public Product Input { get; set; } = new();

    public IActionResult OnGet(int? id)
    {
        if (!ModelState.IsValid) return BadRequest();
        if (id == null) return Page();
        var product = store.All().Find(p => p.Id == id);
        if (product == null) return NotFound("Không tìm thấy sản phẩm.");
        Input = product;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();
        Input.Name = Input.Name.Trim();
        Input.Brand = Input.Brand.Trim();
        var error = store.Save(Input);
        if (error == null) return RedirectToPage("/Admin/Management");
        ModelState.AddModelError("", error);
        return Page();
    }
}
