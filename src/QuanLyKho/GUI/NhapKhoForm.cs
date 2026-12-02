using QuanLyKho.BUS;
using QuanLyKho.Common;
using QuanLyKho.DTO;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.GUI;

public sealed class NhapKhoForm : PageFormBase
{
    private readonly InventoryService _service = new();
    private readonly ComboBox _supplier = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), Width = 270 };
    private readonly DateTimePicker _date = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", Font = new Font("Segoe UI", 10), Width = 270 };
    private readonly TextBox _note = Ui.TextBox("Ghi chú phiếu nhập");
    private readonly ComboBox _material = new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), Width = 260 };
    private readonly NumericUpDown _quantity = new() { Minimum = 0.01m, Maximum = 100000000, DecimalPlaces = 2, Increment = 1, Value = 1, Font = new Font("Segoe UI", 10), Width = 120 };
    private readonly NumericUpDown _price = new() { Minimum = 0, Maximum = 1000000000, DecimalPlaces = 2, ThousandsSeparator = true, Font = new Font("Segoe UI", 10), Width = 150 };
    private readonly DataGridView _grid = new();
    private readonly DataTable _detail = new();
    private readonly Label _total = Ui.Label("Tổng tiền: 0 VNĐ", 12, true, Ui.PrimaryDark);

    public NhapKhoForm() : base("LẬP PHIẾU NHẬP KHO", "Ghi nhận hàng hóa nhập từ nhà cung cấp. Tồn kho được cập nhật tự động sau khi lưu phiếu.")
    { BuildLayout(); LoadChoices(); }

    private void BuildLayout()
    {
        TableLayoutPanel root = new() { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, BackColor = Ui.Background };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 98)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        Panel header = Ui.Card(); header.Dock = DockStyle.Fill; header.Margin = new Padding(0, 0, 0, 10);
        FlowLayoutPanel headerFields = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, AutoScroll = true, BackColor = Color.White };
        AddField(headerFields, "Nhà cung cấp", _supplier, 285); AddField(headerFields, "Ngày nhập", _date, 285); AddField(headerFields, "Ghi chú", _note, 300);
        header.Controls.Add(headerFields);

        Panel detailPanel = Ui.Card(); detailPanel.Dock = DockStyle.Fill; detailPanel.Margin = new Padding(0);
        TableLayoutPanel detailLayout = new() { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        detailLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96)); detailLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        FlowLayoutPanel addBar = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, AutoScroll = true, BackColor = Color.White };
        AddField(addBar, "Vật tư", _material, 270); AddField(addBar, "Số lượng", _quantity, 125); AddField(addBar, "Đơn giá nhập (VNĐ)", _price, 170);
        Button add = Ui.Button("Thêm vào phiếu", Ui.Success); add.Margin = new Padding(10, 27, 4, 4); add.Click += (_, _) => AddLine(); addBar.Controls.Add(add);
        _detail.Columns.Add("MaVT", typeof(string)); _detail.Columns.Add("TenVT", typeof(string)); _detail.Columns.Add("DonViTinh", typeof(string));
        _detail.Columns.Add("SoLuong", typeof(decimal)); _detail.Columns.Add("DonGia", typeof(decimal)); _detail.Columns.Add("ThanhTien", typeof(decimal));
        Ui.StyleGrid(_grid); _grid.DataSource = _detail; _grid.AutoGenerateColumns = true;
        detailLayout.Controls.Add(addBar, 0, 0); detailLayout.Controls.Add(_grid, 0, 1); detailPanel.Controls.Add(detailLayout);

        FlowLayoutPanel footer = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, BackColor = Ui.Background, Padding = new Padding(0, 8, 0, 0) };
        Button save = Ui.Button("Lưu phiếu nhập", Ui.Primary); save.Click += (_, _) => SaveReceipt();
        Button remove = Ui.Button("Xóa dòng", Ui.Danger); remove.Click += (_, _) => RemoveLine();
        _total.AutoSize = true; _total.Margin = new Padding(12, 8, 12, 0);
        footer.Controls.Add(save); footer.Controls.Add(remove); footer.Controls.Add(_total);
        root.Controls.Add(header, 0, 0); root.Controls.Add(detailPanel, 0, 1); root.Controls.Add(footer, 0, 2); PageBody.Controls.Add(root);
        _material.SelectedIndexChanged += (_, _) => SetDefaultPrice();
    }

    private void LoadChoices()
    {
        try
        {
            _supplier.DataSource = _service.GetSupplierChoices(); _supplier.DisplayMember = "TenNCC"; _supplier.ValueMember = "MaNCC";
            _material.DataSource = _service.GetMaterialChoices(); _material.DisplayMember = "TenVT"; _material.ValueMember = "MaVT";
            SetDefaultPrice();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private void SetDefaultPrice()
    {
        if (_material.SelectedItem is DataRowView row && row.Row.Table.Columns.Contains("DonGiaNhap"))
            _price.Value = Math.Max(_price.Minimum, Math.Min(_price.Maximum, Convert.ToDecimal(row["DonGiaNhap"])));
    }

    private void AddLine()
    {
        if (_material.SelectedItem is not DataRowView row) { ShowError(new Exception("Chưa có vật tư. Hãy tạo vật tư trước.")); return; }
        string code = Convert.ToString(row["MaVT"]) ?? "";
        DataRow? existing = _detail.Rows.Cast<DataRow>().FirstOrDefault(x => Convert.ToString(x["MaVT"]) == code);
        if (existing != null)
        {
            existing["SoLuong"] = Convert.ToDecimal(existing["SoLuong"]) + _quantity.Value;
            existing["DonGia"] = _price.Value;
            existing["ThanhTien"] = Convert.ToDecimal(existing["SoLuong"]) * _price.Value;
        }
        else
        {
            _detail.Rows.Add(code, Convert.ToString(row["TenVT"]), Convert.ToString(row["DonViTinh"]), _quantity.Value, _price.Value, _quantity.Value * _price.Value);
        }
        UpdateTotal();
    }

    private void RemoveLine()
    {
        if (_grid.CurrentRow == null || _grid.CurrentRow.Index < 0) return;
        _detail.Rows.RemoveAt(_grid.CurrentRow.Index); UpdateTotal();
    }

    private List<InventoryLine> GetLines() => _detail.Rows.Cast<DataRow>().Select(r => new InventoryLine
    {
        MaVT = Convert.ToString(r["MaVT"]) ?? "", TenVT = Convert.ToString(r["TenVT"]) ?? "",
        DonViTinh = Convert.ToString(r["DonViTinh"]) ?? "", SoLuong = Convert.ToDecimal(r["SoLuong"]), DonGia = Convert.ToDecimal(r["DonGia"])
    }).ToList();

    private void UpdateTotal()
    {
        decimal sum = _detail.Rows.Cast<DataRow>().Sum(r => Convert.ToDecimal(r["ThanhTien"]));
        _total.Text = "Tổng tiền: " + sum.ToString("N0") + " VNĐ";
    }

    private void SaveReceipt()
    {
        try
        {
            if (_supplier.SelectedValue == null) throw new InvalidOperationException("Cần tạo nhà cung cấp trước khi lập phiếu nhập.");
            int id = _service.CreateReceipt(Convert.ToString(_supplier.SelectedValue)!, ProgramSession.User!.TenDangNhap, _date.Value, _note.Text, GetLines());
            MessageBox.Show($"Đã lưu phiếu nhập số PN{id:000000}. Tồn kho đã được cập nhật.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _detail.Clear(); _note.Clear(); UpdateTotal();
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
