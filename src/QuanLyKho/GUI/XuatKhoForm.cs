using QuanLyKho.BUS;
using QuanLyKho.Common;
using QuanLyKho.DTO;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.GUI;

public sealed class XuatKhoForm : PageFormBase
{
    private readonly InventoryService _service = new();
    private readonly TextBox _receiver = Ui.TextBox("Tên người nhận / bộ phận");
    private readonly TextBox _reason = Ui.TextBox("Lý do xuất kho");
    private readonly DateTimePicker _date = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", Font = new Font("Segoe UI", 10), Width = 270 };
    private readonly ComboBox _material = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), Width = 260 };
    private readonly NumericUpDown _quantity = new() { Minimum = 0.01m, Maximum = 100000000, DecimalPlaces = 2, Increment = 1, Value = 1, Font = new Font("Segoe UI", 10), Width = 120 };
    private readonly NumericUpDown _price = new() { Minimum = 0, Maximum = 1000000000, DecimalPlaces = 2, ThousandsSeparator = true, Font = new Font("Segoe UI", 10), Width = 150 };
    private readonly Label _available = Ui.Label("Tồn hiện có: --", 9, true, Ui.Success);
    private readonly DataGridView _grid = new();
    private readonly DataTable _detail = new();
    private readonly Label _total = Ui.Label("Tổng giá trị: 0 VNĐ", 12, true, Ui.PrimaryDark);

    public XuatKhoForm() : base("LẬP PHIẾU XUẤT KHO", "Ghi nhận hàng hóa xuất cho người nhận hoặc bộ phận sử dụng. Hệ thống tự kiểm tra tồn kho trước khi lưu.")
    { BuildLayout(); LoadChoices(); }

    private void BuildLayout()
    {
        TableLayoutPanel root = new() { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, BackColor = Ui.Background };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 98)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        Panel header = Ui.Card(); header.Dock = DockStyle.Fill; header.Margin = new Padding(0, 0, 0, 10);
        FlowLayoutPanel headerFields = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, AutoScroll = true, BackColor = Color.White };
        AddField(headerFields, "Người nhận / bộ phận", _receiver, 260); AddField(headerFields, "Ngày xuất", _date, 285); AddField(headerFields, "Lý do xuất", _reason, 285);
        header.Controls.Add(headerFields);

        Panel detailPanel = Ui.Card(); detailPanel.Dock = DockStyle.Fill; detailPanel.Margin = new Padding(0);
        TableLayoutPanel detailLayout = new() { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100)); detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        FlowLayoutPanel addBar = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, AutoScroll = true, BackColor = Color.White };
        AddField(addBar, "Vật tư", _material, 270); AddField(addBar, "Số lượng xuất", _quantity, 125); AddField(addBar, "Đơn giá tham chiếu (VNĐ)", _price, 170);
        Panel buttons = new() { Width = 180, Height = 80, Margin = new Padding(8, 4, 4, 0), BackColor = Color.White };
        Button add = Ui.Button("Thêm dòng", Ui.Success); add.Location = new Point(0, 0); add.Click += (_, _) => AddLine();
        _available.Location = new Point(0, 42); buttons.Controls.Add(add); buttons.Controls.Add(_available); addBar.Controls.Add(buttons);
        _detail.Columns.Add("MaVT", typeof(string)); _detail.Columns.Add("TenVT", typeof(string)); _detail.Columns.Add("DonViTinh", typeof(string));
        _detail.Columns.Add("SoLuong", typeof(decimal)); _detail.Columns.Add("DonGia", typeof(decimal)); _detail.Columns.Add("ThanhTien", typeof(decimal));
        Ui.StyleGrid(_grid); _grid.DataSource = _detail;
        detailLayout.Controls.Add(addBar, 0, 0); detailLayout.Controls.Add(_grid, 0, 1); detailPanel.Controls.Add(detailLayout);

        FlowLayoutPanel footer = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, BackColor = Ui.Background, Padding = new Padding(0, 8, 0, 0) };
        Button save = Ui.Button("Lưu phiếu xuất", Ui.Primary); save.Click += (_, _) => SaveIssue();
        Button remove = Ui.Button("Xóa dòng", Ui.Danger); remove.Click += (_, _) => RemoveLine();
        _total.Margin = new Padding(12, 8, 12, 0);
        footer.Controls.Add(save); footer.Controls.Add(remove); footer.Controls.Add(_total);
        root.Controls.Add(header, 0, 0); root.Controls.Add(detailPanel, 0, 1); root.Controls.Add(footer, 0, 2); PageBody.Controls.Add(root);
        _material.SelectedIndexChanged += (_, _) => UpdateMaterialInfo();
    }

    private void LoadChoices()
    {
        try { _material.DataSource = _service.GetMaterialChoices(); _material.DisplayMember = "TenVT"; _material.ValueMember = "MaVT"; UpdateMaterialInfo(); }
        catch (Exception ex) { ShowError(ex); }
    }

    private void UpdateMaterialInfo()
    {
        if (_material.SelectedItem is DataRowView row)
        {
            decimal stock = Convert.ToDecimal(row["TonKho"]);
            _available.Text = "Tồn hiện có: " + stock.ToString("N2");
            _available.ForeColor = stock > 0 ? Ui.Success : Ui.Danger;
            _price.Value = Math.Max(_price.Minimum, Math.Min(_price.Maximum, Convert.ToDecimal(row["DonGiaNhap"])));
        }
    }

    private void AddLine()
    {
        if (_material.SelectedItem is not DataRowView row) { ShowError(new Exception("Chưa có vật tư. Hãy tạo vật tư và nhập kho trước.")); return; }
        string code = Convert.ToString(row["MaVT"]) ?? "";
        decimal available = Convert.ToDecimal(row["TonKho"]);
        DataRow? existing = _detail.Rows.Cast<DataRow>().FirstOrDefault(x => Convert.ToString(x["MaVT"]) == code);
        decimal requested = _quantity.Value + (existing == null ? 0 : Convert.ToDecimal(existing["SoLuong"]));
        if (requested > available) { ShowError(new Exception($"Số lượng xuất vượt tồn kho. Tồn hiện có {available:N2} {row["DonViTinh"]}.")); return; }
        if (existing != null)
        {
            existing["SoLuong"] = requested; existing["DonGia"] = _price.Value; existing["ThanhTien"] = requested * _price.Value;
        }
        else _detail.Rows.Add(code, Convert.ToString(row["TenVT"]), Convert.ToString(row["DonViTinh"]), _quantity.Value, _price.Value, _quantity.Value * _price.Value);
        UpdateTotal();
    }

    private void RemoveLine() { if (_grid.CurrentRow == null || _grid.CurrentRow.Index < 0) return; _detail.Rows.RemoveAt(_grid.CurrentRow.Index); UpdateTotal(); }
    private List<InventoryLine> GetLines() => _detail.Rows.Cast<DataRow>().Select(r => new InventoryLine
    {
        MaVT = Convert.ToString(r["MaVT"]) ?? "", TenVT = Convert.ToString(r["TenVT"]) ?? "", DonViTinh = Convert.ToString(r["DonViTinh"]) ?? "",
        SoLuong = Convert.ToDecimal(r["SoLuong"]), DonGia = Convert.ToDecimal(r["DonGia"])
    }).ToList();
    private void UpdateTotal() { _total.Text = "Tổng giá trị: " + _detail.Rows.Cast<DataRow>().Sum(r => Convert.ToDecimal(r["ThanhTien"])).ToString("N0") + " VNĐ"; }

    private void SaveIssue()
    {
        try
        {
            int id = _service.CreateIssue(ProgramSession.User!.TenDangNhap, _date.Value, _receiver.Text, _reason.Text, GetLines());
            MessageBox.Show($"Đã lưu phiếu xuất số PX{id:000000}. Tồn kho đã được cập nhật.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _detail.Clear(); _receiver.Clear(); _reason.Clear(); UpdateTotal(); LoadChoices();
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
