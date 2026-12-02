using QuanLyKho.Common;
using QuanLyKho.DTO;
using System.Drawing;

namespace QuanLyKho.GUI;

public sealed class MainForm : Form
{
    private readonly Panel _pageHost = new();
    private readonly Label _pageHeading = new();
    private readonly Label _userLabel = new();
    private PageFormBase? _currentPage;

    public MainForm()
    {
        SessionUser user = ProgramSession.User ?? throw new InvalidOperationException("Chưa có người dùng đăng nhập.");
        Text = "Phần mềm quản lý kho hàng";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1120, 720);
        BackColor = Ui.Background;
        Font = new Font("Segoe UI", 10);
        BuildLayout(user);
        OpenPage(new DashboardForm());
    }

    private void BuildLayout(SessionUser user)
    {
        Panel sidebar = new() { Dock = DockStyle.Left, Width = 248, BackColor = Ui.PrimaryDark };
        Panel brand = new() { Dock = DockStyle.Top, Height = 106, BackColor = Ui.PrimaryDark, Padding = new Padding(22, 18, 10, 8) };
        Label brandTitle = new() { Text = "KHO HÀNG", Font = new Font("Segoe UI", 21, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(20, 18) };
        Label brandSub = new() { Text = "WAREHOUSE MANAGEMENT", Font = new Font("Segoe UI", 8, FontStyle.Bold), ForeColor = Color.FromArgb(205, 195, 230), AutoSize = true, Location = new Point(23, 55) };
        brand.Controls.Add(brandTitle); brand.Controls.Add(brandSub);

        FlowLayoutPanel nav = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(12, 12, 12, 8), BackColor = Ui.PrimaryDark };
        nav.Controls.Add(NavButton("▦   Tổng quan", () => OpenPage(new DashboardForm())));
        nav.Controls.Add(NavButton("▤   Quản lý vật tư", () => OpenPage(new VatTuForm())));
        nav.Controls.Add(NavButton("▣   Nhà cung cấp", () => OpenPage(new NhaCungCapForm())));
        nav.Controls.Add(NavButton("↓   Nhập kho", () => OpenPage(new NhapKhoForm())));
        nav.Controls.Add(NavButton("↑   Xuất kho", () => OpenPage(new XuatKhoForm())));
        nav.Controls.Add(NavButton("▥   Tồn kho", () => OpenPage(new TonKhoForm())));
        nav.Controls.Add(NavButton("▧   Báo cáo", () => OpenPage(new BaoCaoForm())));
        if (string.Equals(user.VaiTro, "Admin", StringComparison.OrdinalIgnoreCase))
            nav.Controls.Add(NavButton("⚙   Tài khoản", () => OpenPage(new TaiKhoanForm())));
        Panel sideBottom = new() { Dock = DockStyle.Bottom, Height = 92, BackColor = Color.FromArgb(45, 32, 84), Padding = new Padding(16, 10, 10, 10) };
        Label role = new() { Text = user.VaiTro == "Admin" ? "QUẢN TRỊ VIÊN" : "NHÂN VIÊN", ForeColor = Color.FromArgb(196, 185, 220), Font = new Font("Segoe UI", 8, FontStyle.Bold), AutoSize = true, Location = new Point(16, 10) };
        Button logout = new() { Text = "Đăng xuất", Width = 202, Height = 34, Location = new Point(14, 35), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(80, 57, 137), ForeColor = Color.White, Cursor = Cursors.Hand };
        logout.FlatAppearance.BorderSize = 0; logout.Click += (_, _) => Logout();
        sideBottom.Controls.Add(role); sideBottom.Controls.Add(logout);
        sidebar.Controls.Add(nav); sidebar.Controls.Add(sideBottom); sidebar.Controls.Add(brand);

        Panel topbar = new() { Dock = DockStyle.Top, Height = 70, BackColor = Color.White, Padding = new Padding(24, 12, 24, 8) };
        _pageHeading.Text = "TỔNG QUAN"; _pageHeading.Font = new Font("Segoe UI", 15, FontStyle.Bold); _pageHeading.ForeColor = Ui.PrimaryDark; _pageHeading.AutoSize = true; _pageHeading.Location = new Point(24, 20);
        _userLabel.Text = $"Xin chào, {user.HoTen} ({user.TenDangNhap})"; _userLabel.Font = new Font("Segoe UI", 9.5f); _userLabel.ForeColor = Ui.Muted; _userLabel.AutoSize = true; _userLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        topbar.Controls.Add(_pageHeading); topbar.Controls.Add(_userLabel);
        topbar.Resize += (_, _) => _userLabel.Location = new Point(Math.Max(260, topbar.ClientSize.Width - _userLabel.Width - 25), 24);
        _userLabel.Location = new Point(850, 24);

        _pageHost.Dock = DockStyle.Fill; _pageHost.BackColor = Ui.Background; _pageHost.Padding = new Padding(0);
        Controls.Add(_pageHost); Controls.Add(topbar); Controls.Add(sidebar);
    }

    private static Button NavButton(string text, Action action)
    {
        Button b = new()
        {
            Text = text, Width = 216, Height = 45, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 4, 0), Margin = new Padding(0, 4, 0, 4),
            FlatStyle = FlatStyle.Flat, BackColor = Ui.PrimaryDark, ForeColor = Color.FromArgb(235, 232, 245),
            Font = new Font("Segoe UI", 10, FontStyle.Regular), Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Ui.Primary;
        b.Click += (_, _) => action();
        return b;
    }

    private void OpenPage(PageFormBase page)
    {
        if (_currentPage != null)
        {
            _pageHost.Controls.Remove(_currentPage);
            _currentPage.Dispose();
        }
        _currentPage = page;
        page.Dock = DockStyle.Fill;
        page.TopLevel = false;
        page.FormBorderStyle = FormBorderStyle.None;
        _pageHost.Controls.Add(page);
        page.Show();
        _pageHeading.Text = page.Text;
    }

    private void Logout()
    {
        if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        ProgramSession.User = null;
        Close();
    }
}
