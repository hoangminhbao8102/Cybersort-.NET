using System.ComponentModel.DataAnnotations;

namespace ShoeStore.Data;

public sealed class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hãy nhập tên sản phẩm."), StringLength(100)]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Hãy nhập alias."), StringLength(100)]
    [RegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "Dùng chữ thường, số và dấu gạch nối, ví dụ vans-black.")]
    public string Alias { get; set; } = "";

    [Range(typeof(decimal), "0.01", "9999999", ErrorMessage = "Giá phải từ 0,01 đến 9.999.999 USD.")]
    public decimal Price { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required, StringLength(50)]
    public string Brand { get; set; } = "";

    [Required, RegularExpression(@"^/images/shoe-[1-6]\.png$")]
    public string Image { get; set; } = "/images/shoe-1.png";
}
