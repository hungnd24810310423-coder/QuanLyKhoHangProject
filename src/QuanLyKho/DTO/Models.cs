namespace QuanLyKho.DTO;

public sealed class SessionUser
{
    public string TenDangNhap { get; init; } = "";
    public string HoTen { get; init; } = "";
    public string VaiTro { get; init; } = "NhanVien";
}

public sealed class InventoryLine
{
    public string MaVT { get; set; } = "";
    public string TenVT { get; set; } = "";
    public string DonViTinh { get; set; } = "";
    public decimal SoLuong { get; set; }
    public decimal DonGia { get; set; }
    public decimal ThanhTien => SoLuong * DonGia;
}
