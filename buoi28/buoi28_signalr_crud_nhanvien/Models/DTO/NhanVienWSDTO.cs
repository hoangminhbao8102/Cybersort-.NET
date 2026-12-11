using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace NhanVienRealtime.Models.DTO;

// Both SignalR and HttpClient use the default web (camelCase) JSON policy.
public class NhanVienWSDTO
{
    [Range(1, int.MaxValue, ErrorMessage = "Mã nhân viên phải là số nguyên dương.")]
    public int MaNhanVien { get; set; }

    [Required(ErrorMessage = "Hãy nhập tên nhân viên.")]
    [RegularExpression(@"^[\p{L}][\p{L}\p{M} ]*$", ErrorMessage = "Tên chỉ gồm chữ cái và khoảng trắng.")]
    public string TenNhanVien { get; set; } = "";

    [Required(ErrorMessage = "Hãy chọn chức vụ.")]
    public string ChucVu { get; set; } = "Nhân viên";
    public int HeSoChucVu { get; set; } = 1;

    [Required(ErrorMessage = "Hãy nhập lương cơ bản.")]
    [Range(1000000, 20000000, ErrorMessage = "Lương cơ bản phải từ 1.000.000 đến 20.000.000 đ.")]
    public decimal? LuongCoBan { get; set; }

    [Required(ErrorMessage = "Hãy nhập giờ làm.")]
    [Range(80, 200, ErrorMessage = "Giờ làm trong tháng phải từ 80 đến 200.")]
    public decimal? SoGioLamTrongThang { get; set; }

    public static int HeSo(string chucVu) => chucVu switch
    {
        "Sếp" => 3, "Trưởng phòng" => 2, "Nhân viên" => 1, _ => 0
    };

    public string XepLoai() => SoGioLamTrongThang switch
    {
        >= 120 => "Xuất sắc", >= 100 => "Giỏi", >= 80 => "Khá", _ => "Trung bình"
    };
    public static string Tien(decimal? value) =>
        value.HasValue ? value.Value.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ" : "—";
}
