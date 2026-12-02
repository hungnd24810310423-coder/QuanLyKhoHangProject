using Microsoft.Data.SqlClient;
using QuanLyKho.Common;
using QuanLyKho.DTO;

namespace QuanLyKho.DAL;

public sealed class AuthRepository
{
    public SessionUser? Login(string username, string password)
    {
        const string sql = @"SELECT TenDangNhap, MatKhauHash, Salt, HoTen, VaiTro
                             FROM dbo.TaiKhoan WHERE TenDangNhap=@u AND TrangThai=1";
        using SqlConnection cn = Db.CreateConnection();
        cn.Open();
        using SqlCommand cmd = new(sql, cn);
        cmd.Parameters.AddWithValue("@u", username.Trim());
        using SqlDataReader rd = cmd.ExecuteReader();
        if (!rd.Read()) return null;
        string hash = rd.GetString(1);
        string salt = rd.GetString(2);
        if (!PasswordHasher.Verify(password, hash, salt)) return null;
        return new SessionUser
        {
            TenDangNhap = rd.GetString(0),
            HoTen = rd.GetString(3),
            VaiTro = rd.GetString(4)
        };
    }
}
