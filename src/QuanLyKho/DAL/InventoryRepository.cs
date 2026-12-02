using Microsoft.Data.SqlClient;
using QuanLyKho.Common;
using QuanLyKho.DTO;
using System.Data;

namespace QuanLyKho.DAL;

public sealed class InventoryRepository
{
    private static SqlParameter P(string name, SqlDbType type, object? value, int size = 0)
    {
        SqlParameter p = size > 0 ? new SqlParameter(name, type, size) : new SqlParameter(name, type);
        p.Value = value ?? DBNull.Value;
        return p;
    }

    public DataTable GetMaterials(string keyword = "") => Db.Query(@"
        SELECT MaVT, TenVT, DonViTinh, DonGiaNhap, TonToiThieu, TrangThai
        FROM dbo.VatTu
        WHERE (@kw='' OR MaVT LIKE '%' + @kw + '%' OR TenVT LIKE '%' + @kw + '%')
        ORDER BY MaVT", P("@kw", SqlDbType.NVarChar, keyword.Trim(), 150));

    public DataTable GetMaterialChoices() => Db.Query(@"
        SELECT MaVT, TenVT, DonViTinh, DonGiaNhap, TonKho
        FROM dbo.vw_TonKho WHERE TrangThai=1 ORDER BY TenVT");

    public void SaveMaterial(string code, string name, string unit, decimal price, decimal minStock, bool active, bool isUpdate)
    {
        string sql = isUpdate
            ? @"UPDATE dbo.VatTu SET TenVT=@ten, DonViTinh=@dvt, DonGiaNhap=@gia,
                   TonToiThieu=@min, TrangThai=@tt WHERE MaVT=@ma"
            : @"INSERT INTO dbo.VatTu(MaVT,TenVT,DonViTinh,DonGiaNhap,TonToiThieu,TrangThai)
                VALUES(@ma,@ten,@dvt,@gia,@min,@tt)";
        int rows = Db.Execute(sql,
            P("@ma", SqlDbType.VarChar, code.Trim(), 20), P("@ten", SqlDbType.NVarChar, name.Trim(), 150),
            P("@dvt", SqlDbType.NVarChar, unit.Trim(), 30),
            new SqlParameter("@gia", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = price },
            new SqlParameter("@min", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = minStock },
            P("@tt", SqlDbType.Bit, active));
        if (rows == 0) throw new InvalidOperationException("Không tìm thấy vật tư cần cập nhật.");
    }

    public void DeleteMaterial(string code) => Db.Execute("DELETE FROM dbo.VatTu WHERE MaVT=@ma", P("@ma", SqlDbType.VarChar, code, 20));

    public DataTable GetSuppliers(string keyword = "") => Db.Query(@"
        SELECT MaNCC, TenNCC, SDT, Email, DiaChi, TrangThai
        FROM dbo.NhaCungCap
        WHERE (@kw='' OR MaNCC LIKE '%' + @kw + '%' OR TenNCC LIKE '%' + @kw + '%')
        ORDER BY MaNCC", P("@kw", SqlDbType.NVarChar, keyword.Trim(), 150));

    public DataTable GetSupplierChoices() => Db.Query("SELECT MaNCC,TenNCC FROM dbo.NhaCungCap WHERE TrangThai=1 ORDER BY TenNCC");

    public void SaveSupplier(string code, string name, string phone, string email, string address, bool active, bool isUpdate)
    {
        string sql = isUpdate
            ? @"UPDATE dbo.NhaCungCap SET TenNCC=@ten,SDT=@sdt,Email=@email,DiaChi=@dc,TrangThai=@tt WHERE MaNCC=@ma"
            : @"INSERT INTO dbo.NhaCungCap(MaNCC,TenNCC,SDT,Email,DiaChi,TrangThai) VALUES(@ma,@ten,@sdt,@email,@dc,@tt)";
        int rows = Db.Execute(sql,
            P("@ma", SqlDbType.VarChar, code.Trim(), 20), P("@ten", SqlDbType.NVarChar, name.Trim(), 150),
            P("@sdt", SqlDbType.VarChar, NullIfEmpty(phone), 20), P("@email", SqlDbType.VarChar, NullIfEmpty(email), 120),
            P("@dc", SqlDbType.NVarChar, NullIfEmpty(address), 250), P("@tt", SqlDbType.Bit, active));
        if (rows == 0) throw new InvalidOperationException("Không tìm thấy nhà cung cấp cần cập nhật.");
    }

    public void DeleteSupplier(string code) => Db.Execute("DELETE FROM dbo.NhaCungCap WHERE MaNCC=@ma", P("@ma", SqlDbType.VarChar, code, 20));

    private static string? NullIfEmpty(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public DataTable GetStock(string keyword = "") => Db.Query(@"
        SELECT MaVT,TenVT,DonViTinh,DonGiaNhap,TonKho,TonToiThieu,
               CASE WHEN TonKho <= TonToiThieu THEN N'Cần nhập thêm' ELSE N'Đủ hàng' END AS TrangThaiTon
        FROM dbo.vw_TonKho
        WHERE (@kw='' OR MaVT LIKE '%' + @kw + '%' OR TenVT LIKE '%' + @kw + '%')
        ORDER BY CASE WHEN TonKho <= TonToiThieu THEN 0 ELSE 1 END, TenVT",
        P("@kw", SqlDbType.NVarChar, keyword.Trim(), 150));

    public DataTable GetRecentDocuments() => Db.Query(@"
        SELECT TOP 12 LoaiPhieu,MaPhieu,Ngay,TenDoiTac,SoMatHang,TongSoLuong
        FROM
        (
          SELECT N'Nhập kho' AS LoaiPhieu, CAST(pn.MaPN AS NVARCHAR(20)) AS MaPhieu,
                 pn.NgayNhap AS Ngay, ncc.TenNCC AS TenDoiTac,
                 COUNT(ct.MaVT) AS SoMatHang, SUM(ct.SoLuong) AS TongSoLuong
          FROM dbo.PhieuNhap pn JOIN dbo.NhaCungCap ncc ON ncc.MaNCC=pn.MaNCC
          JOIN dbo.ChiTietPhieuNhap ct ON ct.MaPN=pn.MaPN
          GROUP BY pn.MaPN,pn.NgayNhap,ncc.TenNCC
          UNION ALL
          SELECT N'Xuất kho', CAST(px.MaPX AS NVARCHAR(20)), px.NgayXuat, px.NguoiNhan,
                 COUNT(ct.MaVT), SUM(ct.SoLuong)
          FROM dbo.PhieuXuat px JOIN dbo.ChiTietPhieuXuat ct ON ct.MaPX=px.MaPX
          GROUP BY px.MaPX,px.NgayXuat,px.NguoiNhan
        ) q ORDER BY Ngay DESC");

    public (int MaterialCount, int SupplierCount, decimal TotalInventoryValue, int LowStockCount) GetDashboardStats()
    {
        DataTable t = Db.Query(@"
            SELECT
              (SELECT COUNT(*) FROM dbo.VatTu WHERE TrangThai=1) AS SoVatTu,
              (SELECT COUNT(*) FROM dbo.NhaCungCap WHERE TrangThai=1) AS SoNCC,
              (SELECT ISNULL(SUM(TonKho * DonGiaNhap),0) FROM dbo.vw_TonKho WHERE TrangThai=1) AS GiaTriTon,
              (SELECT COUNT(*) FROM dbo.vw_TonKho WHERE TrangThai=1 AND TonKho<=TonToiThieu) AS SapHet");
        DataRow r = t.Rows[0];
        return (Convert.ToInt32(r["SoVatTu"]), Convert.ToInt32(r["SoNCC"]), Convert.ToDecimal(r["GiaTriTon"]), Convert.ToInt32(r["SapHet"]));
    }

    public int CreateReceipt(string supplierCode, string username, DateTime date, string note, List<InventoryLine> lines)
    {
        if (lines.Count == 0) throw new InvalidOperationException("Phiếu nhập phải có ít nhất một vật tư.");
        using SqlConnection cn = Db.CreateConnection();
        cn.Open();
        using SqlTransaction tx = cn.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            using (SqlCommand supplierCheck = new("SELECT MaNCC FROM dbo.NhaCungCap WITH (UPDLOCK,HOLDLOCK) WHERE MaNCC=@ma AND TrangThai=1", cn, tx))
            {
                supplierCheck.Parameters.Add(P("@ma", SqlDbType.VarChar, supplierCode, 20));
                if (supplierCheck.ExecuteScalar() == null)
                    throw new InvalidOperationException("Nhà cung cấp không tồn tại hoặc đã ngừng hợp tác.");
            }
            foreach (var group in lines.GroupBy(x => x.MaVT).OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase))
            {
                using SqlCommand materialCheck = new("SELECT MaVT FROM dbo.VatTu WITH (UPDLOCK,HOLDLOCK) WHERE MaVT=@ma AND TrangThai=1", cn, tx);
                materialCheck.Parameters.Add(P("@ma", SqlDbType.VarChar, group.Key, 20));
                if (materialCheck.ExecuteScalar() == null)
                    throw new InvalidOperationException($"Vật tư {group.Key} không tồn tại hoặc đã ngừng theo dõi.");
            }
            using SqlCommand head = new(@"INSERT INTO dbo.PhieuNhap(MaNCC,TenDangNhap,NgayNhap,GhiChu)
                    OUTPUT INSERTED.MaPN VALUES(@ncc,@user,@date,@note)", cn, tx);
            head.Parameters.Add(P("@ncc", SqlDbType.VarChar, supplierCode, 20));
            head.Parameters.Add(P("@user", SqlDbType.VarChar, username, 50));
            head.Parameters.Add("@date", SqlDbType.DateTime2).Value = date;
            head.Parameters.Add(P("@note", SqlDbType.NVarChar, NullIfEmpty(note), 300));
            int id = Convert.ToInt32(head.ExecuteScalar());
            foreach (InventoryLine line in lines)
            {
                using SqlCommand detail = new(@"INSERT INTO dbo.ChiTietPhieuNhap(MaPN,MaVT,SoLuong,DonGia)
                    VALUES(@id,@ma,@sl,@gia)", cn, tx);
                detail.Parameters.Add("@id", SqlDbType.Int).Value = id;
                detail.Parameters.Add(P("@ma", SqlDbType.VarChar, line.MaVT, 20));
                detail.Parameters.Add(new SqlParameter("@sl", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = line.SoLuong });
                detail.Parameters.Add(new SqlParameter("@gia", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = line.DonGia });
                detail.ExecuteNonQuery();
            }
            tx.Commit();
            return id;
        }
        catch { tx.Rollback(); throw; }
    }

    public int CreateIssue(string username, DateTime date, string receiver, string reason, List<InventoryLine> lines)
    {
        if (lines.Count == 0) throw new InvalidOperationException("Phiếu xuất phải có ít nhất một vật tư.");
        using SqlConnection cn = Db.CreateConnection();
        cn.Open();
        using SqlTransaction tx = cn.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            // Khoa dong vat tu trong giao dich de tranh hai phieu xuat dong thoi lam am ton.
            foreach (var group in lines.GroupBy(x => x.MaVT).OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase))
            {
                using SqlCommand lockCmd = new("SELECT MaVT FROM dbo.VatTu WITH (UPDLOCK,HOLDLOCK) WHERE MaVT=@ma AND TrangThai=1", cn, tx);
                lockCmd.Parameters.Add(P("@ma", SqlDbType.VarChar, group.Key, 20));
                if (lockCmd.ExecuteScalar() == null)
                    throw new InvalidOperationException($"Vật tư {group.Key} không tồn tại hoặc đã ngừng theo dõi.");

                using SqlCommand stockCmd = new(@"
                    SELECT ISNULL((SELECT SUM(SoLuong) FROM dbo.ChiTietPhieuNhap WHERE MaVT=@ma),0)
                         - ISNULL((SELECT SUM(SoLuong) FROM dbo.ChiTietPhieuXuat WHERE MaVT=@ma),0)", cn, tx);
                stockCmd.Parameters.Add(P("@ma", SqlDbType.VarChar, group.Key, 20));
                decimal stock = Convert.ToDecimal(stockCmd.ExecuteScalar());
                decimal requested = group.Sum(x => x.SoLuong);
                if (requested > stock)
                    throw new InvalidOperationException($"Vật tư {group.Key} không đủ tồn kho. Hiện có {stock:N2}, yêu cầu xuất {requested:N2}.");
            }

            using SqlCommand head = new(@"INSERT INTO dbo.PhieuXuat(TenDangNhap,NgayXuat,NguoiNhan,LyDo)
                    OUTPUT INSERTED.MaPX VALUES(@user,@date,@receiver,@reason)", cn, tx);
            head.Parameters.Add(P("@user", SqlDbType.VarChar, username, 50));
            head.Parameters.Add("@date", SqlDbType.DateTime2).Value = date;
            head.Parameters.Add(P("@receiver", SqlDbType.NVarChar, receiver.Trim(), 150));
            head.Parameters.Add(P("@reason", SqlDbType.NVarChar, NullIfEmpty(reason), 300));
            int id = Convert.ToInt32(head.ExecuteScalar());
            foreach (InventoryLine line in lines)
            {
                using SqlCommand detail = new(@"INSERT INTO dbo.ChiTietPhieuXuat(MaPX,MaVT,SoLuong,DonGiaXuat)
                    VALUES(@id,@ma,@sl,@gia)", cn, tx);
                detail.Parameters.Add("@id", SqlDbType.Int).Value = id;
                detail.Parameters.Add(P("@ma", SqlDbType.VarChar, line.MaVT, 20));
                detail.Parameters.Add(new SqlParameter("@sl", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = line.SoLuong });
                detail.Parameters.Add(new SqlParameter("@gia", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = line.DonGia });
                detail.ExecuteNonQuery();
            }
            tx.Commit();
            return id;
        }
        catch { tx.Rollback(); throw; }
    }

    public DataTable GetAccounts() => Db.Query("SELECT TenDangNhap,HoTen,VaiTro,TrangThai,NgayTao FROM dbo.TaiKhoan ORDER BY TenDangNhap");

    public void CreateAccount(string username, string password, string fullName, string role)
    {
        var (hash, salt) = PasswordHasher.Create(password);
        Db.Execute(@"INSERT INTO dbo.TaiKhoan(TenDangNhap,MatKhauHash,Salt,HoTen,VaiTro)
                     VALUES(@u,@h,@s,@name,@role)",
            P("@u", SqlDbType.VarChar, username.Trim(), 50),
            P("@h", SqlDbType.NVarChar, hash, 100), P("@s", SqlDbType.NVarChar, salt, 100),
            P("@name", SqlDbType.NVarChar, fullName.Trim(), 100), P("@role", SqlDbType.NVarChar, role, 20));
    }

    public void SetAccountStatus(string username, bool active) =>
        Db.Execute("UPDATE dbo.TaiKhoan SET TrangThai=@tt WHERE TenDangNhap=@u AND TenDangNhap<>'admin'",
            P("@tt", SqlDbType.Bit, active), P("@u", SqlDbType.VarChar, username, 50));

    public DataTable GetDocumentReport(DateTime from, DateTime to) => Db.Query(@"
        SELECT N'Nhập kho' AS LoaiPhieu,pn.MaPN AS MaPhieu,pn.NgayNhap AS Ngay,
               ncc.TenNCC AS DoiTac,COUNT(ct.MaVT) AS SoMatHang,
               SUM(ct.SoLuong) AS TongSoLuong,SUM(ct.SoLuong*ct.DonGia) AS TongTien
        FROM dbo.PhieuNhap pn JOIN dbo.NhaCungCap ncc ON ncc.MaNCC=pn.MaNCC
        JOIN dbo.ChiTietPhieuNhap ct ON ct.MaPN=pn.MaPN
        WHERE pn.NgayNhap>=@from AND pn.NgayNhap<DATEADD(DAY,1,@to)
        GROUP BY pn.MaPN,pn.NgayNhap,ncc.TenNCC
        UNION ALL
        SELECT N'Xuất kho',px.MaPX,px.NgayXuat,px.NguoiNhan,COUNT(ct.MaVT),
               SUM(ct.SoLuong),SUM(ct.SoLuong*ct.DonGiaXuat)
        FROM dbo.PhieuXuat px JOIN dbo.ChiTietPhieuXuat ct ON ct.MaPX=px.MaPX
        WHERE px.NgayXuat>=@from AND px.NgayXuat<DATEADD(DAY,1,@to)
        GROUP BY px.MaPX,px.NgayXuat,px.NguoiNhan
        ORDER BY Ngay DESC",
        new SqlParameter("@from", SqlDbType.DateTime2) { Value = from.Date },
        new SqlParameter("@to", SqlDbType.DateTime2) { Value = to.Date });
}
