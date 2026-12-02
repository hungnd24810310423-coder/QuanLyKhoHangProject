using QuanLyKho.BUS;
using QuanLyKho.Common;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.GUI;

public sealed class VatTuForm : PageFormBase
{
    private readonly InventoryService _service = new();
    private readonly TextBox _ma = Ui.TextBox("Ví dụ: VT005");
    private readonly TextBox _ten = Ui.TextBox("Tên vật tư / hàng hóa");
    private readonly TextBox _dvt = Ui.TextBox("Ví dụ: Cái, Hộp, Kg");
    private readonly NumericUpDown _gia = new() { Minimum = 0, Maximum = 1000000000, DecimalPlaces = 2, ThousandsSeparator = true, Font = new Font("Segoe UI", 10), Height = 32 };
    private readonly NumericUpDown _tonMin = new() { Minimum = 0, Maximum = 1000000000, DecimalPlaces = 2, ThousandsSeparator = true, Font = new Font("Segoe UI", 10), Height = 32 };
    private readonly CheckBox _active = new() { Text = "Đang kinh doanh / theo dõi", Checked = true, AutoSize = true, Font = new Font("Segoe UI", 9.5f), Margin = new Padding(4, 8, 4, 8) };
    private readonly TextBox _search = Ui.TextBox("Tìm theo mã hoặc tên vật tư...");
    private readonly DataGridView _grid = new();
    private bool _editing;

    public VatTuForm() : base("QUẢN LÝ VẬT TƯ", "Thêm, sửa, xóa và tra cứu danh mục vật tư trong kho.")
    {
        BuildLayout(); LoadData();
    }

    private void BuildLayout()
    {
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Ui.Background };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 330));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Panel editor = Ui.Card(); editor.Dock = DockStyle.Fill; editor.Margin = new Padding(0, 0, 12, 0);
        FlowLayoutPanel fields = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = Color.White };
        fields.Controls.Add(Ui.Label("THÔNG TIN VẬT TƯ", 11, true, Ui.PrimaryDark));
        AddField(fields, "Mã vật tư", _ma, 285); AddField(fields, "Tên vật tư", _ten, 285);
        AddField(fields, "Đơn vị tính", _dvt, 285); AddField(fields, "Đơn giá nhập (VNĐ)", _gia, 285);
        AddField(fields, "Tồn kho tối thiểu", _tonMin, 285); fields.Controls.Add(_active);
        FlowLayoutPanel actions = new() { Width = 290, Height = 94, FlowDirection = FlowDirection.LeftToRight, WrapContents = true, BackColor = Color.White };
        Button save = Ui.Button("Lưu thông tin"); save.Click += (_, _) => Save();
        Button clear = Ui.Button("Làm mới", Color.FromArgb(112, 116, 132)); clear.Click += (_, _) => ClearForm();
        Button delete = Ui.Button("Xóa", Ui.Danger); delete.Click += (_, _) => Delete();
        actions.Controls.Add(save); actions.Controls.Add(clear); actions.Controls.Add(delete); fields.Controls.Add(actions);
        editor.Controls.Add(fields);

        Panel list = Ui.Card(); list.Dock = DockStyle.Fill; list.Margin = new Padding(0);
        TableLayoutPanel listLayout = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        FlowLayoutPanel searchBar = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.White };
        _search.Width = 360; _search.TextChanged += (_, _) => LoadData();
        searchBar.Controls.Add(Ui.Label("DANH SÁCH VẬT TƯ", 11, true, Ui.PrimaryDark)); searchBar.Controls.Add(_search);
        Ui.StyleGrid(_grid); _grid.CellClick += GridCellClick;
        listLayout.Controls.Add(searchBar, 0, 0); listLayout.Controls.Add(_grid, 0, 1); list.Controls.Add(listLayout);
        layout.Controls.Add(editor, 0, 0); layout.Controls.Add(list, 1, 0); PageBody.Controls.Add(layout);
    }

    private void LoadData()
    {
        try { _grid.DataSource = _service.GetMaterials(_search.Text); }
        catch (Exception ex) { ShowError(ex); }
    }

    private void GridCellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        DataGridViewRow r = _grid.Rows[e.RowIndex];
        _ma.Text = Convert.ToString(r.Cells["MaVT"].Value) ?? "";
        _ten.Text = Convert.ToString(r.Cells["TenVT"].Value) ?? "";
        _dvt.Text = Convert.ToString(r.Cells["DonViTinh"].Value) ?? "";
        _gia.Value = Math.Max(_gia.Minimum, Math.Min(_gia.Maximum, Convert.ToDecimal(r.Cells["DonGiaNhap"].Value)));
        _tonMin.Value = Math.Max(_tonMin.Minimum, Math.Min(_tonMin.Maximum, Convert.ToDecimal(r.Cells["TonToiThieu"].Value)));
        _active.Checked = Convert.ToBoolean(r.Cells["TrangThai"].Value);
        _ma.Enabled = false; _editing = true;
    }

    private void Save()
    {
        try
        {
            _service.SaveMaterial(_ma.Text, _ten.Text, _dvt.Text, _gia.Value, _tonMin.Value, _active.Checked, _editing);
            MessageBox.Show("Đã lưu thông tin vật tư.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm(); LoadData();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void Delete()
    {
        if (string.IsNullOrWhiteSpace(_ma.Text)) { ShowError(new Exception("Chọn vật tư cần xóa trong danh sách.")); return; }
        if (MessageBox.Show("Bạn chắc chắn muốn xóa vật tư " + _ma.Text + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { _service.DeleteMaterial(_ma.Text); ClearForm(); LoadData(); }
        catch (Exception ex) { MessageBox.Show("Không thể xóa vật tư đã phát sinh phiếu nhập/xuất. Bạn có thể bỏ chọn trạng thái theo dõi.\n\n" + ex.Message, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
    }

    private void ClearForm()
    {
        _ma.Enabled = true; _ma.Clear(); _ten.Clear(); _dvt.Clear(); _gia.Value = 0; _tonMin.Value = 0; _active.Checked = true; _editing = false; _ma.Focus();
    }
}
