# PHẦN MỀM QUẢN LÝ KHO HÀNG – CHƯƠNG 4

Bộ mã nguồn C# Windows Forms + SQL Server được làm mới từ đầu. Dự án sử dụng mô hình 3 lớp DTO – BUS – DAL, giao diện tạo bằng code (không cần kéo thả Designer).

## 1. Cấu hình

- Visual Studio 2022 (cài workload **.NET desktop development**).
- .NET 8 SDK.
- SQL Server Express, instance: `DESKTOP-TSRKH98\SQLEXPRESS`.
- SQL Server Management Studio (SSMS).
- Database: `QuanLyKhoDB`.

Chuỗi kết nối nằm trong `src/QuanLyKho/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=DESKTOP-TSRKH98\\SQLEXPRESS;Database=QuanLyKhoDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
  }
}
```

Nếu tên máy/instance trên máy khác, chỉ cần sửa `Server=...` thành đúng tên trong cửa sổ Connect của SSMS.

## 2. Tạo CSDL SQL Server

1. Mở SSMS và kết nối bằng Windows Authentication tới `DESKTOP-TSRKH98\SQLEXPRESS`.
2. Chọn **File → Open → File**, mở `Database/01_TaoCSDL_QuanLyKho.sql`.
3. Nhấn **Execute** (hoặc F5). Script tự tạo database `QuanLyKhoDB`, 7 bảng, view tồn kho, index, tài khoản và dữ liệu mẫu.
4. Trong Object Explorer, bấm chuột phải **Databases → Refresh**; kiểm tra `QuanLyKhoDB` đã xuất hiện.

Script có thể chạy lại; các bảng đã có sẽ không bị tạo trùng. Script không xóa dữ liệu cũ.

## 3. Chạy chương trình

1. Mở `QuanLyKho.sln` bằng Visual Studio 2022.
2. Chờ NuGet Restore tải `Microsoft.Data.SqlClient`.
3. Kiểm tra `appsettings.json` có đúng tên SQL Server của bạn.
4. Trong Solution Explorer, chuột phải project `QuanLyKho` → **Set as Startup Project** (nếu chưa được chọn).
5. Nhấn **F5** hoặc nút Start.

Tài khoản đăng nhập lần đầu:

- Tên đăng nhập: `admin`
- Mật khẩu: `Admin@12345`

Sau khi đăng nhập, có thể vào **Tài khoản** để tạo tài khoản nhân viên. Mật khẩu mới được băm PBKDF2-SHA256 trước khi lưu; không lưu mật khẩu thô.

## 4. Các chức năng đã có

| Màn hình | Chức năng |
|---|---|
| Đăng nhập | Kiểm tra kết nối CSDL, xác thực tài khoản đang hoạt động |
| Trang chủ | Thống kê số vật tư, số nhà cung cấp, giá trị tồn kho ước tính, số mặt hàng dưới mức tối thiểu; phiếu nhập/xuất gần đây |
| Quản lý vật tư | Thêm, sửa, xóa, tìm kiếm; theo dõi đơn vị, đơn giá nhập, tồn tối thiểu, trạng thái |
| Nhà cung cấp | Thêm, sửa, xóa, tìm kiếm; số điện thoại, email, địa chỉ, trạng thái |
| Nhập kho | Chọn nhà cung cấp, chọn nhiều vật tư, nhập số lượng và đơn giá, ghi phiếu trong transaction |
| Xuất kho | Chọn nhiều vật tư, người nhận, lý do; kiểm tra số tồn trước khi ghi phiếu; transaction có khóa dòng để chống xuất âm kho khi có nhiều người thao tác |
| Tồn kho | Tính tồn tự động = tổng nhập − tổng xuất; tìm kiếm và cảnh báo hàng dưới mức tối thiểu |
| Báo cáo | Thống kê phiếu nhập/xuất theo khoảng ngày và tổng giá trị |
| Tài khoản | Chỉ Admin thấy chức năng; tạo tài khoản, chọn vai trò, khóa/mở khóa tài khoản |

## 5. Mô hình dữ liệu (tóm tắt)

- `TaiKhoan` (PK `TenDangNhap`): lưu tài khoản, hash, salt, họ tên, vai trò, trạng thái.
- `NhaCungCap` (PK `MaNCC`): thông tin nhà cung cấp.
- `VatTu` (PK `MaVT`): danh mục vật tư, đơn vị tính, đơn giá nhập tham chiếu, tồn tối thiểu.
- `PhieuNhap` (PK `MaPN`, FK `MaNCC`, FK `TenDangNhap`): thông tin chung phiếu nhập.
- `ChiTietPhieuNhap` (PK ghép `MaPN`, `MaVT`; FK tới phiếu nhập và vật tư): số lượng, đơn giá nhập.
- `PhieuXuat` (PK `MaPX`, FK `TenDangNhap`): thông tin chung phiếu xuất.
- `ChiTietPhieuXuat` (PK ghép `MaPX`, `MaVT`; FK tới phiếu xuất và vật tư): số lượng, đơn giá tham chiếu xuất.
- `vw_TonKho` (VIEW): tính số lượng tồn từ chi tiết nhập trừ chi tiết xuất, không phải bảng nhập tay.

Quan hệ: Nhà cung cấp 1–N Phiếu nhập; Tài khoản 1–N Phiếu nhập và 1–N Phiếu xuất; Phiếu nhập 1–N Chi tiết phiếu nhập; Phiếu xuất 1–N Chi tiết phiếu xuất; Vật tư 1–N chi tiết nhập và 1–N chi tiết xuất.

## 6. Cấu trúc mã nguồn

```text
QuanLyKho.sln
Database/
  01_TaoCSDL_QuanLyKho.sql
src/QuanLyKho/
  Common/       Kết nối CSDL, giao diện dùng chung, băm mật khẩu
  DTO/          Các đối tượng dữ liệu
  DAL/          Truy vấn SQL và thao tác transaction
  BUS/          Kiểm tra nghiệp vụ
  GUI/          Login, trang chủ, vật tư, nhà cung cấp, nhập, xuất, tồn, báo cáo, tài khoản
  appsettings.json
```

## 7. Lưu ý nghiệp vụ

- Số tồn chỉ thay đổi khi ghi phiếu nhập/xuất; không cho người dùng sửa trực tiếp số tồn.
- Không cho xuất vượt số lượng tồn. Việc kiểm tra được thực hiện lại trong transaction ở SQL Server, không chỉ dựa trên số liệu đang hiển thị trên giao diện.
- Vật tư/nhà cung cấp đã phát sinh giao dịch không thể xóa do khóa ngoại; hãy chuyển trạng thái sang ngừng theo dõi/ngừng hợp tác.
- Giá trị tồn kho trên trang chủ là số ước tính: `Tồn kho × Đơn giá nhập hiện tại`.
