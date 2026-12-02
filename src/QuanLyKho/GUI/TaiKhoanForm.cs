using QuanLyKho.BUS;
using QuanLyKho.Common;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.GUI;

public sealed class TaiKhoanForm : PageFormBase
{
    private readonly InventoryService _service = new();
    private readonly TextBox _username = Ui.TextBox("Tên đăng nhập");
    private readonly TextBox _password = new() { PlaceholderText = "Mật khẩu tối thiểu 8 ký tự", UseSystemPasswordChar = true, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10), Height = 32, Width = 220, Margin = new Padding(3, 4, 3, 8) };
    private readonly TextBox _fullName = Ui.TextBox("Họ và tên nhân viên");
    private readonly ComboBox _role = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), Width = 270 };
    private readonly DataGridView _grid = new();

    public TaiKhoanForm() : base("QUẢN LÝ TÀI KHOẢN", "Tạo tài khoản nhân viên và phân quyền sử dụng phần mềm.")
    {
        BuildLayout(); LoadData();
    }

    private void BuildLayout()
    {
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Panel editor = Ui.Card(); editor.Dock = DockStyle.Fill; editor.Margin = new Padding(0, 0, 12, 0);
        FlowLayoutPanel fields = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.White };
        fields.Controls.Add(Ui.Label("TẠO TÀI KHOẢN", 11, true, Ui.PrimaryDark));
        AddField(fields, "Tên đăng nhập", _username, 285); AddField(fields, "Mật khẩu", _password, 285); AddField(fields, "Họ tên", _fullName, 285);
        _role.Items.AddRange(new object[] { "NhanVien", "Admin" }); _role.SelectedIndex = 0;
        AddField(fields, "Vai trò", _role, 285);
        Button create = Ui.Button("Tạo tài khoản"); create.Click += (_, _) => CreateAccount(); fields.Controls.Add(create);
        Button toggle = Ui.Button("Khóa / Mở khóa", Ui.Accent); toggle.Width = 160; toggle.Click += (_, _) => ToggleStatus(); fields.Controls.Add(toggle);
        editor.Controls.Add(fields);
        Panel list = Ui.Card(); list.Dock = DockStyle.Fill; list.Margin = new Padding(0);
        Ui.StyleGrid(_grid); _grid.CellClick += (_, e) => { if (e.RowIndex >= 0) _username.Text = Convert.ToString(_grid.Rows[e.RowIndex].Cells["TenDangNhap"].Value) ?? ""; };
        list.Controls.Add(_grid);
        layout.Controls.Add(editor, 0, 0); layout.Controls.Add(list, 1, 0); PageBody.Controls.Add(layout);
    }

    private void LoadData() { try { _grid.DataSource = _service.GetAccounts(); } catch (Exception ex) { ShowError(ex); } }
    private void CreateAccount()
    {
        try
        {
            _service.CreateAccount(_username.Text, _password.Text, _fullName.Text, Convert.ToString(_role.SelectedItem) ?? "NhanVien");
            MessageBox.Show("Đã tạo tài khoản. Mật khẩu được lưu dưới dạng mã băm PBKDF2-SHA256.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _username.Clear(); _password.Clear(); _fullName.Clear(); LoadData();
        }
        catch (Exception ex) { ShowError(ex); }
    }
    private void ToggleStatus()
    {
        if (string.IsNullOrWhiteSpace(_username.Text)) { ShowError(new Exception("Chọn tài khoản trong danh sách.")); return; }
        try
        {
            DataTable table = _service.GetAccounts();
            DataRow? row = table.Rows.Cast<DataRow>().FirstOrDefault(x => Convert.ToString(x["TenDangNhap"]) == _username.Text);
            if (row == null) throw new InvalidOperationException("Không tìm thấy tài khoản.");
            bool active = Convert.ToBoolean(row["TrangThai"]);
            _service.SetAccountStatus(_username.Text, !active); LoadData();
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
