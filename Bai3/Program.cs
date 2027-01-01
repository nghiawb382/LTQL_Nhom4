using Microsoft.Data.Sqlite;

Console.OutputEncoding = System.Text.Encoding.UTF8;

using var cn = new SqliteConnection("Data Source=HoaDon.db");
cn.Open();

TaoDuLieu();
void TaoDuLieu()
{
    using var cmd = cn.CreateCommand();

    cmd.CommandText = """
        CREATE TABLE IF NOT EXISTS HoaDon(
            MaHD TEXT NOT NULL,
            TenSP TEXT NOT NULL,
            SoLuong INTEGER NOT NULL CHECK (SoLuong > 0),
            TGMua TEXT NOT NULL,
            Gia INTEGER NOT NULL CHECK (Gia > 0),
            ThanhTien INTEGER NOT NULL CHECK (ThanhTien > 0),
            PRIMARY KEY (MaHD, TenSP)
        );

        INSERT OR IGNORE INTO HoaDon
        (MaHD, TenSP, SoLuong, TGMua, Gia, ThanhTien)
        VALUES
        ('HD01', 'SP01', 5, '2027-10-01 07:59:00', 25000, 125000),
        ('HD01', 'SP02', 3, '2027-10-01 07:59:00', 30000, 90000),
        ('HD02', 'SP01', 1, '2027-10-01 08:00:00', 27000, 27000),
        ('HD03', 'SP02', 2, '2027-10-01 08:17:00', 30000, 60000),
        ('HD04', 'SP01', 1, '2027-10-01 08:30:00', 27000, 27000),
        ('HD04', 'SP02', 1, '2027-10-01 08:30:00', 30000, 30000),
        ('HD04', 'SP03', 1, '2027-01-01 08:30:00', 27000, 27000);
        """;

    cmd.ExecuteNonQuery();
}


using var cmdTienKet = cn.CreateCommand();
cmdTienKet.CommandText = "SELECT COALESCE(SUM(ThanhTien), 0) FROM HoaDon";
int tienKet = Convert.ToInt32(cmdTienKet.ExecuteScalar());

Console.WriteLine($"Tiền trong két ban đầu: {tienKet:N0} VNĐ");

Console.WriteLine("Bài toán 3: Trả vượt số lượng đã mua");

while (true)
{
    Console.Write("Nhập mã hóa đơn: ");
    string mahd = Console.ReadLine()?.Trim() ?? "";

    Console.Write("Nhập mã sản phẩm: ");
    string masp = Console.ReadLine()?.Trim() ?? "";

    int soLuongMua;
    int donGia;

    using (var cmd = cn.CreateCommand())
    {
        cmd.CommandText = """
            SELECT SoLuong, Gia
            FROM HoaDon
            WHERE MaHD = @MaHD AND TenSP = @MaSP
            """;

        cmd.Parameters.AddWithValue("@MaHD", mahd);
        cmd.Parameters.AddWithValue("@MaSP", masp);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
        {
            Console.WriteLine("Không tìm thấy sản phẩm trong hóa đơn!");
            continue;
        }

        soLuongMua = reader.GetInt32(0);
        donGia = reader.GetInt32(1);
    }

    Console.WriteLine($"Số lượng đã mua: {soLuongMua}");
    Console.WriteLine($"Đơn giá: {donGia:N0} VNĐ");

    Console.Write("Số lượng trả: ");
    if (!int.TryParse(Console.ReadLine()?.Trim(), out int soluong))
    {
        Console.WriteLine("Số lượng không hợp lệ!");
        continue;
    }

    if (soluong <= 0)
        break;

    if (soluong > soLuongMua)
    {
        Console.WriteLine("Số lượng trả vượt số lượng đã mua!");
        continue;
    }

    int tienTraKhach = soluong * donGia;

    tienKet -= tienTraKhach;

    Console.WriteLine($"Tiền trả lại khách: {tienTraKhach:N0} VNĐ");
    Console.WriteLine($"Tiền trong két còn lại: {tienKet:N0} VNĐ");
}