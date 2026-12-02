using QuanLyKho.Common;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyKho.GUI;

public class PageFormBase : Form
{
    protected readonly Panel PageBody = new();

    protected PageFormBase(string title, string subtitle)
    {
        Text = title;
        FormBorderStyle = FormBorderStyle.None;
        TopLevel = false;
        Dock = DockStyle.Fill;
        BackColor = Ui.Background;
        Padding = new Padding(22, 18, 22, 18);
        AutoScaleMode = AutoScaleMode.Font;

        TableLayoutPanel root = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = Ui.Background };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Panel heading = new() { Dock = DockStyle.Fill, BackColor = Ui.Background };
        FlowLayoutPanel headFlow = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
        headFlow.Controls.Add(Ui.PageTitle(title));
        headFlow.Controls.Add(Ui.PageSubtitle(subtitle));
        heading.Controls.Add(headFlow);
        PageBody.Dock = DockStyle.Fill;
        PageBody.BackColor = Ui.Background;
        root.Controls.Add(heading, 0, 0);
        root.Controls.Add(PageBody, 0, 1);
        Controls.Add(root);
    }

    protected static void AddField(FlowLayoutPanel host, string caption, Control control, int width = 275)
    {
        Panel field = new() { Width = width, Height = 65, Margin = new Padding(3, 2, 3, 4), BackColor = Color.White };
        Label label = Ui.Label(caption, 9, true, Ui.Muted);
        label.Location = new Point(0, 0);
        control.Location = new Point(0, 25);
        control.Width = width - 8;
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        field.Controls.Add(label);
        field.Controls.Add(control);
        host.Controls.Add(field);
    }

    protected static void ShowError(Exception ex)
        => MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
