#:package Microsoft.Data.Sqlite@10.0.*
#:property PublishAot=false
using System.Globalization;
using Microsoft.Data.Sqlite;

Console.OutputEncoding = System.Text.Encoding.UTF8;

using var cn = new SqliteConnection("Data Source=QuanLyGia.db");
cn.Open();

TaoDuLieu();

Console.WriteLine("Bài toán 1: Tra giá theo chi nhánh và thời điểm");
while (true)
{
    Console.Write("\nMã chi nhánh: ");
    var maCN = Console.ReadLine()?.Trim().ToUpper();
    if (string.IsNullOrEmpty(maCN)) break;

    Console.Write("Thời điểm (dd/MM/yyyy HH:mm): ");
    if (DateTime.TryParseExact(Console.ReadLine()?.Trim(), "dd/MM/yyyy HH:mm",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
        TraGia(maCN, t.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
    else
        Console.WriteLine("Sai định dạng thời gian.");
}

void TaoDuLieu()
{
    using var cmd = cn.CreateCommand();
    cmd.CommandText = """
        CREATE TABLE IF NOT EXISTS ChiNhanh(MaCN TEXT PRIMARY KEY, TenCN TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS SanPham(MaSP TEXT PRIMARY KEY, TenSP TEXT NOT NULL);
        CREATE TABLE IF NOT EXISTS LichGia(
            MaCN    TEXT NOT NULL REFERENCES ChiNhanh(MaCN),
            MaSP    TEXT NOT NULL REFERENCES SanPham(MaSP),
            BatDau  TEXT NOT NULL,
            KetThuc TEXT NULL,
            DonGia  INTEGER NOT NULL CHECK (DonGia > 0),
            PRIMARY KEY (MaCN, MaSP, BatDau),
            CHECK (KetThuc IS NULL OR KetThuc > BatDau)
        );

        INSERT OR IGNORE INTO ChiNhanh VALUES ('CN01','Chi nhánh 1'), ('CN02','Chi nhánh 2');
        INSERT OR IGNORE INTO SanPham VALUES ('SP01','Cà phê');
        INSERT OR IGNORE INTO LichGia VALUES
            ('CN01', 'SP01', '2026-10-01 00:00:00', '2026-10-07 08:00:00', 25000),
            ('CN01', 'SP01', '2026-10-07 08:00:00', '2026-10-10 00:00:00', 27000),
            ('CN01', 'SP01', '2026-10-07 10:00:00', '2026-10-07 16:00:00', 27500),
            ('CN01', 'SP01', '2026-10-10 00:00:00', NULL, 26000),
            ('CN02', 'SP01', '2026-10-01 00:00:00', NULL, 25000);
        """;
    cmd.ExecuteNonQuery();
}

void TraGia(string maCN, string t, string maSP = "SP01")
{
    using var cmd = cn.CreateCommand();
    cmd.CommandText = """
        SELECT DonGia FROM LichGia
        WHERE MaCN = $cn AND MaSP = $sp
          AND BatDau <= $t
          AND (KetThuc IS NULL OR $t < KetThuc);
        """;
    cmd.Parameters.AddWithValue("$cn", maCN);
    cmd.Parameters.AddWithValue("$sp", maSP);
    cmd.Parameters.AddWithValue("$t", t);

    var gia = new List<long>();
    using var r = cmd.ExecuteReader();
    while (r.Read()) gia.Add(r.GetInt64(0));

    var ketQua = gia.Count switch
    {
        0 => "Thiếu giá, dừng chốt",
        1 => $"{gia[0]} đồng",
        _ => "Nhiều giá, kiểm tra lại lịch"
    };
    Console.WriteLine($"{maCN} | {t} | {ketQua}");
}