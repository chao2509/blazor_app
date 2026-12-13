using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace blazor_app.Models;

public class NhanVienWSDTO
{
    [JsonPropertyName("maNhanVien")]
    [Range(1, int.MaxValue, ErrorMessage = "Mã nhân viên phải là số nguyên lớn hơn 0.")]
    public int MaNhanVien { get; set; }

    [JsonPropertyName("tenNhanVien")]
    [Required(ErrorMessage = "Vui lòng nhập tên nhân viên.")]
    // \p{M} để nhận cả tiếng Việt gõ dạng tổ hợp (chữ + dấu rời)
    [RegularExpression(@"^[\p{L}\p{M}\s]+$", ErrorMessage = "Tên chỉ được chứa chữ và khoảng trắng.")]
    public string TenNhanVien { get; set; } = "";

    [JsonPropertyName("chucVu")]
    [Required(ErrorMessage = "Vui lòng chọn chức vụ.")]
    public string ChucVu { get; set; } = "";

    [JsonPropertyName("heSoChucVu")]
    [Range(1, 100, ErrorMessage = "Chọn chức vụ để có hệ số.")]
    public double HeSoChucVu { get; set; }

    // Kiểu nullable để xóa trắng được ô nhập khi đang bind theo oninput
    [JsonPropertyName("luongCoBan")]
    [Required(ErrorMessage = "Vui lòng nhập lương cơ bản.")]
    [Range(1_000_000d, 20_000_000d, ErrorMessage = "Lương cơ bản từ 1.000.000 đến 20.000.000.")]
    public double? LuongCoBan { get; set; }

    [JsonPropertyName("soGioLamTrongThang")]
    [Required(ErrorMessage = "Vui lòng nhập số giờ làm.")]
    [Range(80d, 200d, ErrorMessage = "Giờ làm trong tháng từ 80 đến 200.")]
    public double? SoGioLamTrongThang { get; set; }

    // Chép dữ liệu vào chính object đang gắn với EditForm để form không bị dựng lại
    public void CopyFrom(NhanVienWSDTO other)
    {
        MaNhanVien = other.MaNhanVien;
        TenNhanVien = other.TenNhanVien;
        ChucVu = other.ChucVu;
        HeSoChucVu = other.HeSoChucVu;
        LuongCoBan = other.LuongCoBan;
        SoGioLamTrongThang = other.SoGioLamTrongThang;
    }
}
