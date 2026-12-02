using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.Common;

public static class Ui
{
    public static readonly Color Primary = Color.FromArgb(82, 58, 145);
    public static readonly Color PrimaryDark = Color.FromArgb(54, 39, 99);
    public static readonly Color Accent = Color.FromArgb(122, 94, 190);
    public static readonly Color Background = Color.FromArgb(246, 247, 251);
    public static readonly Color Text = Color.FromArgb(42, 45, 58);
    public static readonly Color Muted = Color.FromArgb(112, 116, 132);
    public static readonly Color Border = Color.FromArgb(226, 228, 236);
    public static readonly Color Danger = Color.FromArgb(199, 67, 78);
    public static readonly Color Success = Color.FromArgb(45, 145, 105);

    public static Label Label(string text, int size = 10, bool bold = false, Color? color = null)
        => new() { Text = text, AutoSize = true, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = color ?? Text, Margin = new Padding(3, 7, 3, 5) };

    public static TextBox TextBox(string placeholder = "")
        => new() { PlaceholderText = placeholder, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10), Height = 32, Width = 220, Margin = new Padding(3, 4, 3, 8) };

    public static Button Button(string text, Color? back = null, Color? fore = null)
    {
        Button b = new()
        {
            Text = text, BackColor = back ?? Primary, ForeColor = fore ?? Color.White,
            FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Height = 36, Width = 112, Cursor = Cursors.Hand, Margin = new Padding(4),
            UseVisualStyleBackColor = false
        };
        b.FlatAppearance.BorderSize = 0;
        b.FlatAppearance.MouseOverBackColor = Color.FromArgb(Math.Max(0, (back ?? Primary).R - 15), Math.Max(0, (back ?? Primary).G - 15), Math.Max(0, (back ?? Primary).B - 15));
        return b;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryDark;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        grid.ColumnHeadersHeight = 38;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(229, 222, 246);
        grid.DefaultCellStyle.SelectionForeColor = Text;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 248, 252);
        grid.RowTemplate.Height = 32;
        grid.GridColor = Border;
        grid.Dock = DockStyle.Fill;
    }

    public static Panel Card()
        => new() { BackColor = Color.White, Padding = new Padding(16), Margin = new Padding(8), BorderStyle = BorderStyle.FixedSingle };

    public static Label PageTitle(string text)
        => new() { Text = text, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = PrimaryDark, AutoSize = true, Margin = new Padding(0, 0, 0, 3) };

    public static Label PageSubtitle(string text)
        => new() { Text = text, Font = new Font("Segoe UI", 9.5f), ForeColor = Muted, AutoSize = true, Margin = new Padding(0, 0, 0, 12) };
}
