using QuanLyKho.BUS;
using QuanLyKho.Common;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.GUI;

public sealed class DashboardForm : PageFormBase
{
    private readonly InventoryService _service = new();
    private readonly DataGridView _grid = new();

    public DashboardForm() : base("TỔNG QUAN KHO HÀNG", "Theo dõi nhanh tình hình vật tư, nhà cung cấp và các giao dịch kho gần đây.")
    {
        Build(); LoadData();
    }

    private void Build()
    {
        TableLayoutPanel root = new() { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Ui.Background };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 135)); root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        TableLayoutPanel cards = new() { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, BackColor = Ui.Background };
        for (int i = 0; i < 4; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        cards.Controls.Add(MakeCard("MẶT HÀNG ĐANG THEO DÕI", "0", Ui.Primary), 0, 0);
        cards.Controls.Add(MakeCard("NHÀ CUNG CẤP", "0", Ui.Accent), 1, 0);
        cards.Controls.Add(MakeCard("GIÁ TRỊ TỒN KHO ƯỚC TÍNH", "0 VNĐ", Ui.Success), 2, 0);
        cards.Controls.Add(MakeCard("MẶT HÀNG SẮP HẾT", "0", Ui.Danger), 3, 0);

        Panel recent = Ui.Card(); recent.Dock = DockStyle.Fill; recent.Margin = new Padding(8, 8, 8, 0);
        TableLayoutPanel recentLayout = new() { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        recentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42)); recentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        recentLayout.Controls.Add(Ui.Label("GIAO DỊCH NHẬP / XUẤT GẦN ĐÂY", 11, true, Ui.PrimaryDark), 0, 0);
        Ui.StyleGrid(_grid); recentLayout.Controls.Add(_grid, 0, 1); recent.Controls.Add(recentLayout);
        root.Controls.Add(cards, 0, 0); root.Controls.Add(recent, 0, 1); PageBody.Controls.Add(root);
    }

    private static Panel MakeCard(string title, string value, Color accent)
    {
        Panel card = Ui.Card(); card.Dock = DockStyle.Fill; card.Margin = new Padding(8);
        Panel stripe = new() { Dock = DockStyle.Left, Width = 6, BackColor = accent };
        FlowLayoutPanel flow = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12, 8, 4, 4) };
        Label heading = Ui.Label(title, 9, true, Ui.Muted);
        Label number = new() { Text = value, Name = "metric", Font = new Font("Segoe UI", 23, FontStyle.Bold), ForeColor = Ui.PrimaryDark, AutoSize = true, Margin = new Padding(2, 8, 2, 0) };
        flow.Controls.Add(heading); flow.Controls.Add(number); card.Controls.Add(flow); card.Controls.Add(stripe);
        return card;
    }


    private void LoadData()
    {
        try
        {
            var stats = _service.GetDashboardStats();
            string[] values = { stats.MaterialCount.ToString(), stats.SupplierCount.ToString(), stats.TotalInventoryValue.ToString("N0") + " VNĐ", stats.LowStockCount.ToString() };
            if (PageBody.Controls.Count > 0 && PageBody.Controls[0] is TableLayoutPanel root && root.Controls.Count > 0 && root.Controls[0] is TableLayoutPanel cards)
            {
                for (int i = 0; i < Math.Min(4, cards.Controls.Count); i++)
                {
                    Label? number = FindMetric(cards.Controls[i]);
                    if (number != null) number.Text = values[i];
                }
            }
            _grid.DataSource = _service.GetRecentDocuments();
        }
        catch (Exception ex) { ShowError(ex); }
    }

    private static Label? FindMetric(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            if (c is Label l && l.Name == "metric") return l;
            Label? found = FindMetric(c); if (found != null) return found;
        }
        return null;
    }
}
