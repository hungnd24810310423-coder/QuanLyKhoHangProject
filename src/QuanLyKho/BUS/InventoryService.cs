using QuanLyKho.DAL;
using QuanLyKho.DTO;
using System.Data;

namespace QuanLyKho.BUS;

public sealed class InventoryService
{
    private readonly InventoryRepository _repo = new();

    public DataTable GetMaterials(string keyword = "") => _repo.GetMaterials(keyword);
    public DataTable GetMaterialChoices() => _repo.GetMaterialChoices();
    public void SaveMaterial(string code, string name, string unit, decimal price, decimal minStock, bool active, bool update)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(unit))
            throw new ArgumentException("Mã vật tư, tên vật tư và đơn vị tính không được để trống.");
        if (price < 0 || minStock < 0) throw new ArgumentException("Đơn giá và tồn tối thiểu không được âm.");
        _repo.SaveMaterial(code, name, unit, price, minStock, active, update);
    }
    public void DeleteMaterial(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Chọn vật tư cần xóa.");
        _repo.DeleteMaterial(code);
    }
    public DataTable GetSuppliers(string keyword = "") => _repo.GetSuppliers(keyword);
    public DataTable GetSupplierChoices() => _repo.GetSupplierChoices();
    public void SaveSupplier(string code, string name, string phone, string email, string address, bool active, bool update)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Mã nhà cung cấp và tên nhà cung cấp không được để trống.");
        _repo.SaveSupplier(code, name, phone, email, address, active, update);
    }
    public void DeleteSupplier(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Chọn nhà cung cấp cần xóa.");
        _repo.DeleteSupplier(code);
    }
    public DataTable GetStock(string keyword = "") => _repo.GetStock(keyword);
    public DataTable GetRecentDocuments() => _repo.GetRecentDocuments();
    public (int MaterialCount, int SupplierCount, decimal TotalInventoryValue, int LowStockCount) GetDashboardStats() => _repo.GetDashboardStats();
    public int CreateReceipt(string supplier, string user, DateTime date, string note, List<InventoryLine> lines)
    {
        if (string.IsNullOrWhiteSpace(supplier)) throw new ArgumentException("Vui lòng chọn nhà cung cấp.");
        ValidateLines(lines);
        return _repo.CreateReceipt(supplier, user, date, note, lines);
    }
    public int CreateIssue(string user, DateTime date, string receiver, string reason, List<InventoryLine> lines)
    {
        if (string.IsNullOrWhiteSpace(receiver)) throw new ArgumentException("Vui lòng nhập người nhận / bộ phận nhận.");
        ValidateLines(lines);
        return _repo.CreateIssue(user, date, receiver, reason, lines);
    }
    private static void ValidateLines(List<InventoryLine> lines)
    {
        if (lines.Count == 0) throw new ArgumentException("Phiếu phải có ít nhất một dòng vật tư.");
        if (lines.Any(x => string.IsNullOrWhiteSpace(x.MaVT) || x.SoLuong <= 0 || x.DonGia < 0))
            throw new ArgumentException("Dữ liệu chi tiết phiếu không hợp lệ.");
        if (lines.GroupBy(x => x.MaVT, StringComparer.OrdinalIgnoreCase).Any(g => g.Count() > 1))
            throw new ArgumentException("Một vật tư chỉ được xuất hiện một lần trong chi tiết phiếu. Hãy gộp số lượng trước khi lưu.");
    }
    public DataTable GetAccounts() => _repo.GetAccounts();
    public void CreateAccount(string username, string password, string name, string role)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Vui lòng nhập tên đăng nhập, mật khẩu và họ tên.");
        if (password.Length < 8) throw new ArgumentException("Mật khẩu cần ít nhất 8 ký tự.");
        _repo.CreateAccount(username, password, name, role);
    }
    public void SetAccountStatus(string username, bool active) => _repo.SetAccountStatus(username, active);
    public DataTable GetDocumentReport(DateTime from, DateTime to) => _repo.GetDocumentReport(from, to);
}
