using QuanLyKho.BUS;
using QuanLyKho.Common;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.GUI;

public sealed class NhaCungCapForm : PageFormBase
{
    private readonly InventoryService _service = new();
    private readonly TextBox _ma = Ui.TextBox("Ví dụ: NCC003");
    private readonly TextBox _ten = Ui.TextBox("Tên nhà cung cấp");
    private readonly TextBox _sdt = Ui.TextBox("Số điện thoại");
    private readonly TextBox _email = Ui.TextBox("Email");
    private readonly TextBox _diachi = Ui.TextBox("Địa chỉ");
    private readonly CheckBox _active = new() { Text = "Đang hợp tác", Checked = true, AutoSize = true, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(4, 8, 4, 8) };
    private readonly TextBox _search = Ui.TextBox("Tìm theo mã hoặc tên nhà cung cấp...");
    private readonly DataGridView _grid = new();
    private bool _editing;

    public NhaCungCapForm() : base("QUẢN LÝ NHÀ CUNG CẤP", "Lưu trữ thông tin đơn vị cung ứng hàng hóa, vật tư.")
    { BuildLayout(); LoadData(); }

    private void BuildLayout()
    {
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 2 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Panel editor = Ui.Card(); editor.Dock = DockStyle.Fill; editor.Margin = new Padding(0, 0, 12, 0);
        FlowLayoutPanel fields = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.White };
        fields.Controls.Add(Ui.Label("THÔNG TIN NHÀ CUNG CẤP", 11, true, Ui.PrimaryDark));
        AddField(fields, "Mã nhà cung cấp", _ma, 285); AddField(fields, "Tên nhà cung cấp", _ten, 285);
        AddField(fields, "Số điện thoại", _sdt, 285); AddField(fields, "Email", _email, 285); AddField(fields, "Địa chỉ", _diachi, 285);
        fields.Controls.Add(_active);
        FlowLayoutPanel actions = new() { Width = 290, Height = 94, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, BackColor = Color.White };
        Button save = Ui.Button("Lưu thông tin"); save.Click += (_, _) => Save();
        Button clear = Ui.Button("Làm mới", Color.FromArgb(112, 116, 132)); clear.Click += (_, _) => ClearForm();
        Button delete = Ui.Button("Xóa", Ui.Danger); delete.Click += (_, _) => Delete();
        actions.Controls.Add(save); actions.Controls.Add(clear); actions.Controls.Add(delete); fields.Controls.Add(actions); editor.Controls.Add(fields);

        Panel list = Ui.Card(); list.Dock = DockStyle.Fill; list.Margin = new Padding(0);
        TableLayoutPanel listLayout = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        FlowLayoutPanel searchBar = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.White };
        _search.Width = 360; _search.TextChanged += (_, _) => LoadData();
        searchBar.Controls.Add(Ui.Label("DANH SÁCH NHÀ CUNG CẤP", 11, true, Ui.PrimaryDark)); searchBar.Controls.Add(_search);
        Ui.StyleGrid(_grid); _grid.CellClick += GridCellClick;
        listLayout.Controls.Add(searchBar, 0, 0); listLayout.Controls.Add(_grid, 0, 1); list.Controls.Add(listLayout);
        layout.Controls.Add(editor, 0, 0); layout.Controls.Add(list, 1, 0); PageBody.Controls.Add(layout);
    }

    private void LoadData() { try { _grid.DataSource = _service.GetSuppliers(_search.Text); } catch (Exception ex) { ShowError(ex); } }
    private void GridCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return; DataGridViewRow r = _grid.Rows[e.RowIndex];
        _ma.Text = Convert.ToString(r.Cells["MaNCC"].Value) ?? ""; _ten.Text = Convert.ToString(r.Cells["TenNCC"].Value) ?? "";
        _sdt.Text = Convert.ToString(r.Cells["SDT"].Value) ?? ""; _email.Text = Convert.ToString(r.Cells["Email"].Value) ?? "";
        _diachi.Text = Convert.ToString(r.Cells["DiaChi"].Value) ?? ""; _active.Checked = Convert.ToBoolean(r.Cells["TrangThai"].Value);
        _ma.Enabled = false; _editing = true;
    }
    private void Save()
    {
        try { _service.SaveSupplier(_ma.Text, _ten.Text, _sdt.Text, _email.Text, _diachi.Text, _active.Checked, _editing); MessageBox.Show("Đã lưu nhà cung cấp."); ClearForm(); LoadData(); }
        catch (Exception ex) { ShowError(ex); }
    }
    private void Delete()
    {
        if (string.IsNullOrWhiteSpace(_ma.Text)) { ShowError(new Exception("Chọn nhà cung cấp cần xóa.")); return; }
        if (MessageBox.Show("Xóa nhà cung cấp " + _ma.Text + "?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try { _service.DeleteSupplier(_ma.Text); ClearForm(); LoadData(); }
        catch (Exception ex) { MessageBox.Show("Nhà cung cấp đã được sử dụng trong phiếu nhập nên không thể xóa. Hãy bỏ chọn trạng thái hợp tác.\n" + ex.Message); }
    }
    private void ClearForm() { _ma.Enabled = true; _ma.Clear(); _ten.Clear(); _sdt.Clear(); _email.Clear(); _diachi.Clear(); _active.Checked = true; _editing = false; _ma.Focus(); }
}
