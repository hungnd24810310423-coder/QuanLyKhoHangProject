using QuanLyKho.DAL;
using QuanLyKho.DTO;

namespace QuanLyKho.BUS;

public sealed class AuthService
{
    private readonly AuthRepository _repository = new();
    public SessionUser? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.");
        return _repository.Login(username, password);
    }
}
