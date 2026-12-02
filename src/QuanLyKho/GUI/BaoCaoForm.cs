using QuanLyKho.BUS;
using QuanLyKho.Common;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.GUI;

public sealed class BaoCaoForm : PageFormBase
{
    private readonly InventoryService _service = new();
    private readonly DateTimePicker _from = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30), Width = 145, Font = new Font("Segoe UI", 10) };
    private readonly DateTimePicker _to = new() { Format = DateTimePickerFormat.Short, Value = DateTime.Today, Width = 145, Font = new Font("Segoe UI", 10) };
    private readonly DataGridView _grid = new();
    private readonly Label _summary = Ui.Label("Tổng hợp: --", 11, true, Ui.PrimaryDark);

    public BaoCaoForm() : base("BÁO CÁO NHẬP - XUẤT KHO", "Thống kê chứng từ nhập và xuất theo khoảng thời gian.")
    {
        Panel card = Ui.Card(); card.Dock = DockStyle.Fill; card.Margin = new Padding(0);
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        FlowLayoutPanel filters = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.White };
        filters.Controls.Add(Ui.Label("Từ ngày", 9, true)); filters.Controls.Add(_from);
        filters.Controls.Add(Ui.Label("Đến ngày", 9, true)); filters.Controls.Add(_to);
        Button search = Ui.Button("Thống kê"); search.Click += (_, _) => LoadData(); filters.Controls.Add(search); filters.Controls.Add(_summary);
        Ui.StyleGrid(_grid);
        layout.Controls.Add(filters, 0, 0); layout.Controls.Add(_grid, 0, 1); card.Controls.Add(layout); PageBody.Controls.Add(card);
        LoadData();
    }

    private void LoadData()
    {
        try
        {
            if (_from.Value.Date > _to.Value.Date) throw new InvalidOperationException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            var table = _service.GetDocumentReport(_from.Value.Date, _to.Value.Date);
            _grid.DataSource = table;
            decimal totalIn = 0, totalOut = 0;
            foreach (System.Data.DataRow row in table.Rows)
            {
                string type = Convert.ToString(row["LoaiPhieu"]) ?? "";
                decimal amount = row["TongTien"] == DBNull.Value ? 0 : Convert.ToDecimal(row["TongTien"]);
                if (type == "Nhập kho") totalIn += amount; else totalOut += amount;
            }
            _summary.Text = $"Tổng nhập: {totalIn:N0} VNĐ   |   Tổng xuất: {totalOut:N0} VNĐ";
        }
        catch (Exception ex) { ShowError(ex); }
    }
}
