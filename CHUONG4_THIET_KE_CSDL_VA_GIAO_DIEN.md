# CHƯƠNG 4: THIẾT KẾ LOGIC CƠ SỞ DỮ LIỆU VÀ GIAO DIỆN WINDOWS FORMS

## 4.1. Mô hình quan hệ của cơ sở dữ liệu

Hệ thống quản lý kho hàng sử dụng SQL Server, gồm bảy bảng dữ liệu chính và một khung nhìn (VIEW) để tính số lượng tồn kho.

### 4.1.1. Danh sách bảng

| Bảng | Khóa chính | Thuộc tính chính | Khóa ngoại |
|---|---|---|---|
| TaiKhoan | TenDangNhap | MatKhauHash, Salt, HoTen, VaiTro, TrangThai, NgayTao | — |
| NhaCungCap | MaNCC | TenNCC, SDT, Email, DiaChi, TrangThai, NgayTao | — |
| VatTu | MaVT | TenVT, DonViTinh, DonGiaNhap, TonToiThieu, TrangThai, NgayTao | — |
| PhieuNhap | MaPN | NgayNhap, GhiChu | MaNCC → NhaCungCap; TenDangNhap → TaiKhoan |
| ChiTietPhieuNhap | MaPN + MaVT | SoLuong, DonGia | MaPN → PhieuNhap; MaVT → VatTu |
| PhieuXuat | MaPX | NgayXuat, NguoiNhan, LyDo | TenDangNhap → TaiKhoan |
| ChiTietPhieuXuat | MaPX + MaVT | SoLuong, DonGiaXuat | MaPX → PhieuXuat; MaVT → VatTu |

### 4.1.2. Mô tả quan hệ

- Một nhà cung cấp có thể được ghi nhận trong nhiều phiếu nhập; một phiếu nhập chỉ thuộc về một nhà cung cấp.
- Một tài khoản có thể lập nhiều phiếu nhập và nhiều phiếu xuất.
- Một phiếu nhập có nhiều dòng chi tiết; mỗi dòng chi tiết tham chiếu đến một vật tư.
- Một phiếu xuất có nhiều dòng chi tiết; mỗi dòng chi tiết tham chiếu đến một vật tư.
- Một vật tư có thể xuất hiện trong nhiều chi tiết phiếu nhập và chi tiết phiếu xuất.
- `vw_TonKho` tính `TonKho = SUM(ChiTietPhieuNhap.SoLuong) - SUM(ChiTietPhieuXuat.SoLuong)` theo từng mã vật tư.

### 4.1.3. Ràng buộc dữ liệu và xử lý giao dịch

Các bảng sử dụng khóa chính, khóa ngoại và CHECK constraint để đảm bảo tính toàn vẹn. Số lượng nhập/xuất phải lớn hơn 0; đơn giá và tồn tối thiểu không âm. Câu lệnh SQL trong DAL sử dụng tham số để tránh ghép chuỗi truy vấn từ dữ liệu nhập.

Khi lưu phiếu nhập hoặc phiếu xuất, chương trình thực hiện trong `SqlTransaction`. Riêng phiếu xuất sử dụng mức cô lập `Serializable` và khóa dòng vật tư (`UPDLOCK`, `HOLDLOCK`) trước khi kiểm tra tồn, nhằm ngăn hai thao tác đồng thời làm cho số tồn âm. Nếu bất kỳ chi tiết nào không hợp lệ, transaction được rollback.

## 4.2. Thiết kế giao diện Windows Forms

Giao diện được xây dựng bằng C# Windows Forms. Các màn hình sử dụng tông màu tím – trắng, thanh điều hướng bên trái, tiêu đề chức năng phía trên, các vùng nhập liệu và DataGridView hiển thị danh sách. Các control được tạo bằng code trong từng Form nên không phụ thuộc file Designer.

### 4.2.1. Form đăng nhập

Form đăng nhập gồm tên đăng nhập, mật khẩu, nút Đăng nhập và Thoát. Hệ thống kiểm tra kết nối SQL Server, sau đó xác thực tài khoản và kiểm tra trạng thái hoạt động. Mật khẩu được xác thực bằng PBKDF2-SHA256 với salt riêng.

### 4.2.2. Form trang chủ

Trang chủ gồm các thẻ thống kê: số vật tư đang theo dõi, số nhà cung cấp, giá trị tồn kho ước tính và số mặt hàng dưới mức tồn tối thiểu. Bên dưới là danh sách phiếu nhập/xuất gần đây.

### 4.2.3. Form quản lý vật tư

Khu vực nhập liệu gồm mã vật tư, tên vật tư, đơn vị tính, đơn giá nhập, tồn tối thiểu và trạng thái theo dõi. Khu vực danh sách dùng DataGridView, có tìm kiếm. Chức năng gồm thêm, sửa, xóa, làm mới.

### 4.2.4. Form quản lý nhà cung cấp

Form quản lý nhà cung cấp có mã, tên, số điện thoại, email, địa chỉ và trạng thái hợp tác. Danh sách hiển thị trong DataGridView và hỗ trợ tìm kiếm, thêm, sửa, xóa.

### 4.2.5. Form lập phiếu nhập kho

Người dùng chọn nhà cung cấp, ngày nhập, ghi chú; tiếp theo chọn vật tư, số lượng và đơn giá để thêm vào danh sách chi tiết. Chương trình tính thành tiền từng dòng và tổng phiếu. Khi lưu, thông tin phiếu và chi tiết được ghi trong cùng một transaction.

### 4.2.6. Form lập phiếu xuất kho

Người dùng nhập người nhận/bộ phận, ngày xuất, lý do; sau đó chọn vật tư, số lượng và đơn giá tham chiếu. Form hiển thị số tồn hiện có và không cho thêm số lượng vượt tồn. Khi lưu, DAL kiểm tra lại tồn kho trong transaction trước khi ghi chứng từ.

### 4.2.7. Form tra cứu tồn kho

Form hiển thị mã, tên vật tư, đơn vị tính, đơn giá nhập, số lượng tồn, tồn tối thiểu và trạng thái. Mặt hàng có số tồn nhỏ hơn hoặc bằng mức tối thiểu được đánh dấu “Cần nhập thêm”. Số tồn được lấy từ VIEW `vw_TonKho`.

### 4.2.8. Form báo cáo nhập – xuất

Người dùng chọn ngày bắt đầu và ngày kết thúc. Bảng báo cáo hiển thị loại phiếu, mã phiếu, ngày, đối tác/người nhận, số mặt hàng, tổng số lượng và tổng tiền. Phần cuối hiển thị tổng giá trị nhập và xuất trong khoảng đã chọn.

### 4.2.9. Form quản lý tài khoản

Chỉ tài khoản vai trò Admin được truy cập. Form cho phép tạo tài khoản, chọn vai trò Admin/Nhân viên và khóa hoặc mở khóa tài khoản. Tài khoản admin mặc định không thể bị khóa bởi chức năng này.

## 4.3. Triển khai chương trình

Mã nguồn được tổ chức theo mô hình ba lớp:

- **DTO:** các đối tượng dữ liệu và phiên đăng nhập.
- **BUS:** kiểm tra dữ liệu và quy tắc nghiệp vụ trước khi gọi DAL.
- **DAL:** kết nối SQL Server, truy vấn tham số hóa, transaction và ánh xạ kết quả.
- **GUI:** các form giao diện và xử lý sự kiện người dùng.

File `Database/01_TaoCSDL_QuanLyKho.sql` tạo database, bảng, view, index và dữ liệu mẫu. File `src/QuanLyKho/appsettings.json` chứa chuỗi kết nối SQL Server. Sau khi tạo CSDL, mở `QuanLyKho.sln` bằng Visual Studio 2022, restore NuGet và chạy project `QuanLyKho`.
