using QuanLyKho.BUS;
using QuanLyKho.Common;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.GUI;

public sealed class TonKhoForm : PageFormBase
{
    private readonly InventoryService _service = new();
    private readonly TextBox _search = Ui.TextBox("Tìm mã hoặc tên vật tư...");
    private readonly DataGridView _grid = new();

    public TonKhoForm() : base("TRA CỨU TỒN KHO", "Số tồn được tính tự động bằng tổng nhập trừ tổng xuất. Hàng dưới mức tối thiểu sẽ được cảnh báo.")
    {
        Panel card = Ui.Card(); card.Dock = DockStyle.Fill; card.Margin = new Padding(0);
        TableLayoutPanel layout = new() { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48)); layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        FlowLayoutPanel search = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.White };
        _search.Width = 360; _search.TextChanged += (_, _) => LoadData();
        Button refresh = Ui.Button("Làm mới", Ui.Accent); refresh.Click += (_, _) => LoadData();
        search.Controls.Add(Ui.Label("DANH SÁCH TỒN KHO", 11, true, Ui.PrimaryDark)); search.Controls.Add(_search); search.Controls.Add(refresh);
        Ui.StyleGrid(_grid); _grid.CellFormatting += (_, e) =>
        {
            if (_grid.Columns[e.ColumnIndex].Name == "TrangThaiTon" && e.Value != null)
            {
                bool low = Convert.ToString(e.Value) == "Cần nhập thêm";
                e.CellStyle.ForeColor = low ? Ui.Danger : Ui.Success;
                e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        };
        layout.Controls.Add(search, 0, 0); layout.Controls.Add(_grid, 0, 1); card.Controls.Add(layout); PageBody.Controls.Add(card);
        LoadData();
    }

    private void LoadData()
    {
        try { _grid.DataSource = _service.GetStock(_search.Text); }
        catch (Exception ex) { ShowError(ex); }
    }
}
