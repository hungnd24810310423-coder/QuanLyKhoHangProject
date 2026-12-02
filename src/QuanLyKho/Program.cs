using QuanLyKho.GUI;

namespace QuanLyKho;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ứng dụng gặp lỗi không mong muốn:\n" + ex.Message,
                "Lỗi ứng dụng", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
