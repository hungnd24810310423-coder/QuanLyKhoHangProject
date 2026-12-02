using QuanLyKho.BUS;
using QuanLyKho.Common;
using QuanLyKho.DTO;
using System.Drawing;

namespace QuanLyKho.GUI;

public sealed class LoginForm : Form
{
    private readonly AuthService _auth = new();
    private readonly TextBox _username = Ui.TextBox("Tên đăng nhập");
    private readonly TextBox _password = Ui.TextBox("Mật khẩu");
    private readonly Label _status = new() { AutoSize = true, ForeColor = Ui.Danger, Font = new Font("Segoe UI", 9) };

    public LoginForm()
    {
        Text = "Đăng nhập - Quản lý kho hàng";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(930, 570);
        BackColor = Ui.Background;
        Font = new Font("Segoe UI", 10);
        BuildLayout();
        AcceptButton = _loginButton;
        Shown += (_, _) => _username.Focus();
    }

    private Button _loginButton = new();

    private void BuildLayout()
    {
        Panel banner = new() { Dock = DockStyle.Left, Width = 390, BackColor = Ui.PrimaryDark };
        Panel accent = new() { Dock = DockStyle.Top, Height = 8, BackColor = Ui.Accent };
        Label brand = new()
        {
            Text = "WAREHOUSE\nMANAGEMENT",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 25, FontStyle.Bold),
            Location = new Point(42, 155),
            AutoSize = true
        };
        Label description = new()
        {
            Text = "PHẦN MỀM QUẢN LÝ KHO HÀNG\nQuản lý vật tư • Nhập kho • Xuất kho • Tồn kho",
            ForeColor = Color.FromArgb(222, 215, 241),
            Font = new Font("Segoe UI", 10),
            Location = new Point(45, 255),
            AutoSize = true
        };
        Label version = new() { Text = "ĐỒ ÁN LẬP TRÌNH .NET  |  WINDOWS FORMS", ForeColor = Color.FromArgb(200, 190, 226), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(45, 500) };
        banner.Controls.Add(brand); banner.Controls.Add(description); banner.Controls.Add(version); banner.Controls.Add(accent);

        Panel right = new() { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(55, 55, 55, 35) };
        Label title = new() { Text = "ĐĂNG NHẬP HỆ THỐNG", Font = new Font("Segoe UI", 21, FontStyle.Bold), ForeColor = Ui.PrimaryDark, AutoSize = true, Location = new Point(55, 80) };
        Label subtitle = new() { Text = "Vui lòng nhập thông tin tài khoản của bạn", Font = new Font("Segoe UI", 9.5f), ForeColor = Ui.Muted, AutoSize = true, Location = new Point(58, 125) };
        Label userLabel = Ui.Label("TÊN ĐĂNG NHẬP", 9, true, Ui.Muted); userLabel.Location = new Point(58, 190);
        _username.Location = new Point(58, 218); _username.Width = 360; _username.Height = 38;
        Label passLabel = Ui.Label("MẬT KHẨU", 9, true, Ui.Muted); passLabel.Location = new Point(58, 278);
        _password.Location = new Point(58, 306); _password.Width = 360; _password.Height = 38; _password.UseSystemPasswordChar = true;
        _loginButton = Ui.Button("ĐĂNG NHẬP", Ui.Primary); _loginButton.Location = new Point(58, 380); _loginButton.Size = new Size(360, 44); _loginButton.Click += (_, _) => Login();
        Button exit = Ui.Button("THOÁT", Color.FromArgb(112, 116, 132)); exit.Location = new Point(58, 435); exit.Size = new Size(360, 38); exit.Click += (_, _) => Close();
        _status.Location = new Point(58, 350); _status.MaximumSize = new Size(360, 0);
        Label defaultAccount = new()
        {
            Text = "Tài khoản lần đầu: admin   |   Mật khẩu: Admin@12345",
            ForeColor = Ui.Muted,
            Font = new Font("Segoe UI", 8.5f),
            AutoSize = true,
            Location = new Point(58, 492)
        };
        right.Controls.AddRange(new Control[] { title, subtitle, userLabel, _username, passLabel, _password, _status, _loginButton, exit, defaultAccount });
        Controls.Add(right); Controls.Add(banner);
    }

    private void Login()
    {
        _status.Text = "";
        _loginButton.Enabled = false;
        try
        {
            Db.TestConnection();
            SessionUser? user = _auth.Login(_username.Text, _password.Text);
            if (user == null)
            {
                _status.Text = "Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản đã bị khóa.";
                _password.SelectAll(); _password.Focus();
                return;
            }

            ProgramSession.User = user;
            MainForm main = new();
            main.FormClosed += (_, _) => Close();
            Hide();
            main.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Không thể đăng nhập. Hãy kiểm tra SQL Server và database QuanLyKhoDB đã được tạo chưa.\n\n" + ex.Message,
                "Lỗi kết nối / đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { _loginButton.Enabled = true; }
    }
}
