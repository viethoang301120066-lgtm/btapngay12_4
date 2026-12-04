using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class ThongKeDAL
    {
        public List<HoaDonDTO> GetPaidInvoices(DateTime fromDate, DateTime toDate, string? loaiBanFilter)
        {
            DateTime start = fromDate.Date;
            DateTime endExclusive = toDate.Date.AddDays(1);
            bool filterType = !string.IsNullOrWhiteSpace(loaiBanFilter) && loaiBanFilter != "Tất cả bàn";

            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    return InMemoryBilliardsStore.HoaDons
                        .Where(h => h.TrangThai
                            && h.GioBatDau >= start && h.GioBatDau < endExclusive
                            && (!filterType || string.Equals(h.LoaiBan, loaiBanFilter, StringComparison.OrdinalIgnoreCase)))
                        .OrderBy(h => h.GioBatDau)
                        .ToList();
                }
            }

            string sql = @"
                SELECT hd.MaHD, hd.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio,
                       hd.GioBatDau, hd.GioKetThuc, hd.TienGioChoi, hd.TienDichVu, hd.GiamGia, hd.TrangThai
                FROM dbo.HoaDon hd
                INNER JOIN dbo.BanBida b ON b.MaBan = hd.MaBan
                WHERE hd.TrangThai = 1
                  AND hd.GioBatDau >= @FromDate AND hd.GioBatDau < @ToDateExclusive"
                + (filterType ? " AND b.LoaiBan = @LoaiBan" : string.Empty)
                + " ORDER BY hd.GioBatDau;";

            var list = new List<HoaDonDTO>();
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FromDate", start);
            cmd.Parameters.AddWithValue("@ToDateExclusive", endExclusive);
            if (filterType) cmd.Parameters.AddWithValue("@LoaiBan", loaiBanFilter!);

            conn.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new HoaDonDTO
                {
                    MaHD = rdr.GetInt32(0),
                    MaBan = rdr.GetInt32(1),
                    TenBan = rdr.GetString(2),
                    LoaiBan = rdr.GetString(3),
                    GiaTheoGio = rdr.GetDecimal(4),
                    GioBatDau = rdr.GetDateTime(5),
                    GioKetThuc = rdr.IsDBNull(6) ? null : rdr.GetDateTime(6),
                    TienGioChoi = rdr.GetDecimal(7),
                    TienDichVu = rdr.GetDecimal(8),
                    GiamGia = rdr.GetDecimal(9),
                    TrangThai = rdr.GetBoolean(10)
                });
            }
            return list;
        }

        public List<TopServiceDTO> GetTopSellingServices(DateTime fromDate, DateTime toDate, int topCount = 5)
        {
            DateTime start = fromDate.Date;
            DateTime endExclusive = toDate.Date.AddDays(1);

            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    var validIds = InMemoryBilliardsStore.HoaDons
                        .Where(h => h.TrangThai && h.GioBatDau >= start && h.GioBatDau < endExclusive)
                        .Select(h => h.MaHD)
                        .ToHashSet();

                    return InMemoryBilliardsStore.ChiTietHoaDons
                        .Where(c => validIds.Contains(c.MaHD))
                        .GroupBy(c => new { c.MaDV, c.TenDV, c.LoaiDV })
                        .Select(g => new TopServiceDTO
                        {
                            MaDV = g.Key.MaDV,
                            TenDV = g.Key.TenDV,
                            LoaiDV = g.Key.LoaiDV,
                            TongSoLuongBan = g.Sum(x => x.SoLuong),
                            TongDoanhThu = g.Sum(x => x.ThanhTien)
                        })
                        .OrderByDescending(x => x.TongSoLuongBan)
                        .ThenByDescending(x => x.TongDoanhThu)
                        .Take(topCount)
                        .ToList();
                }
            }

            string sql = $@"
                SELECT TOP ({topCount}) dv.MaDV, dv.TenDV, dv.LoaiDV,
                       SUM(ct.SoLuong) AS TongSoLuongBan,
                       SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.HoaDon hd ON hd.MaHD = ct.MaHD
                INNER JOIN dbo.MenuDichVu dv ON dv.MaDV = ct.MaDV
                WHERE hd.TrangThai = 1
                  AND hd.GioBatDau >= @FromDate AND hd.GioBatDau < @ToDateExclusive
                GROUP BY dv.MaDV, dv.TenDV, dv.LoaiDV
                ORDER BY TongSoLuongBan DESC, TongDoanhThu DESC;";

            var list = new List<TopServiceDTO>();
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@FromDate", start);
            cmd.Parameters.AddWithValue("@ToDateExclusive", endExclusive);
            conn.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new TopServiceDTO
                {
                    MaDV = rdr.GetInt32(0),
                    TenDV = rdr.GetString(1),
                    LoaiDV = rdr.GetString(2),
                    TongSoLuongBan = rdr.GetInt32(3),
                    TongDoanhThu = rdr.GetDecimal(4)
                });
            }
            return list;
        }

        /// <summary>
        /// Lọc các mặt hàng thuộc nhóm 'Đồ ăn', 'Đồ uống' có TonKho <= threshold (mặc định 10).
        /// </summary>
        public List<LowStockItemDTO> GetLowStockItems(int threshold = 10)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    return InMemoryBilliardsStore.MenuDichVus
                        .Where(m => !m.LaPhuKien && m.TonKho <= threshold)
                        .OrderBy(m => m.TonKho)
                        .ThenBy(m => m.TenDV)
                        .Select(m => new LowStockItemDTO
                        {
                            MaDV = m.MaDV,
                            TenDV = m.TenDV,
                            LoaiDV = m.LoaiDV,
                            DonGia = m.DonGia,
                            TonKho = m.TonKho,
                            DinhMucToiThieu = threshold
                        })
                        .ToList();
                }
            }

            const string sql = @"
                SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho
                FROM dbo.MenuDichVu
                WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống') AND TonKho <= @Threshold
                ORDER BY TonKho ASC, TenDV ASC;";

            var list = new List<LowStockItemDTO>();
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Threshold", threshold);
            conn.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new LowStockItemDTO
                {
                    MaDV = rdr.GetInt32(0),
                    TenDV = rdr.GetString(1),
                    LoaiDV = rdr.GetString(2),
                    DonGia = rdr.GetDecimal(3),
                    TonKho = rdr.GetInt32(4),
                    DinhMucToiThieu = threshold
                });
            }
            return list;
        }
    }
}
