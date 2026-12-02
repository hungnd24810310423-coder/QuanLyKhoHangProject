using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.Json;

namespace QuanLyKho.Common;

public static class Db
{
    private static string? _connectionString;

    public static string ConnectionString
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_connectionString)) return _connectionString;
            string file = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(file))
                throw new FileNotFoundException("Không tìm thấy appsettings.json trong thư mục chạy ứng dụng.", file);
            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(file));
            _connectionString = doc.RootElement.GetProperty("ConnectionStrings")
                .GetProperty("DefaultConnection").GetString();
            if (string.IsNullOrWhiteSpace(_connectionString))
                throw new InvalidOperationException("Chuỗi kết nối DefaultConnection đang trống.");
            return _connectionString;
        }
    }

    public static SqlConnection CreateConnection() => new(ConnectionString);

    public static void TestConnection()
    {
        using SqlConnection cn = CreateConnection();
        cn.Open();
    }

    public static DataTable Query(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection cn = CreateConnection();
        using SqlCommand cmd = new(sql, cn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        using SqlDataAdapter adapter = new(cmd);
        DataTable table = new();
        adapter.Fill(table);
        return table;
    }

    public static int Execute(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection cn = CreateConnection();
        cn.Open();
        using SqlCommand cmd = new(sql, cn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteNonQuery();
    }

    public static object? Scalar(string sql, params SqlParameter[] parameters)
    {
        using SqlConnection cn = CreateConnection();
        cn.Open();
        using SqlCommand cmd = new(sql, cn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        return cmd.ExecuteScalar();
    }
}
