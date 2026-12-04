using System.Text;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new();
        private readonly BanBidaDAL _banDal = new();

        public (KpiSummaryDTO Kpi,
                List<DailyRevenueDTO> DailyRevenues,
                List<TableTypeRevenueDTO> TableTypeRevenues,
                List<TablePerformanceDTO> TablePerformances,
                List<TimeSlotStatDTO> TimeSlots) GetRevenueReport(DateTime fromDate, DateTime toDate, string loaiBanFilter)
        {
            var invoices = _dal.GetPaidInvoices(fromDate, toDate, loaiBanFilter);
            var allTables = _banDal.GetAllTables();

            var kpi = new KpiSummaryDTO
            {
                TongTienGio = invoices.Sum(i => i.TienGioChoi),
                TongTienDichVu = invoices.Sum(i => i.TienDichVu),
                TongGiamGia = invoices.Sum(i => i.GiamGia),
                TongDoanhThu = invoices.Sum(i => i.TongThanhToan),
                TongLuotKhach = invoices.Count
            };

            // 1. Doanh thu theo ngày
            var dailyMap = invoices
                .GroupBy(i => i.GioBatDau.Date)
                .ToDictionary(g => g.Key, g => g.ToList());

            var dailyList = new List<DailyRevenueDTO>();
            int totalDays = Math.Min(31, Math.Max(1, (toDate.Date - fromDate.Date).Days + 1));
            for (int d = 0; d < totalDays; d++)
            {
                DateTime day = fromDate.Date.AddDays(d);
                dailyMap.TryGetValue(day, out var dayInvoices);
                dayInvoices ??= new List<HoaDonDTO>();
                dailyList.Add(new DailyRevenueDTO
                {
                    Ngay = day,
                    TienGioChoi = dayInvoices.Sum(x => x.TienGioChoi),
                    TienDichVu = dayInvoices.Sum(x => x.TienDichVu),
                    GiamGia = dayInvoices.Sum(x => x.GiamGia),
                    SoHoaDon = dayInvoices.Count
                });
            }

            // 2. Tỷ trọng doanh thu theo loại bàn
            decimal totalRev = invoices.Sum(i => i.TongThanhToan);
            var tableCountsByType = allTables
                .GroupBy(t => t.LoaiBan)
                .ToDictionary(g => g.Key, g => g.Count());

            var typeRevs = invoices
                .GroupBy(i => i.LoaiBan)
                .Select(g =>
                {
                    decimal rev = g.Sum(x => x.TongThanhToan);
                    tableCountsByType.TryGetValue(g.Key, out int count);
                    return new TableTypeRevenueDTO
                    {
                        LoaiBan = g.Key,
                        SoBan = count,
                        DoanhThu = rev,
                        TyTrongPhanTram = totalRev > 0 ? Math.Round(rev * 100m / totalRev, 1) : 0
                    };
                })
                .OrderByDescending(x => x.DoanhThu)
                .ToList();

            // 3. Hiệu suất khai thác từng bàn
            var perfList = invoices
                .GroupBy(i => new { i.MaBan, i.TenBan, i.LoaiBan })
                .Select(g => new TablePerformanceDTO
                {
                    MaBan = g.Key.MaBan,
                    TenBan = g.Key.TenBan,
                    LoaiBan = g.Key.LoaiBan,
                    SoLuotMo = g.Count(),
                    TongGioChoi = Math.Round(g.Sum(x => x.GioKetThuc.HasValue ? Math.Max(0.25, (x.GioKetThuc.Value - x.GioBatDau).TotalHours) : 0), 1),
                    DoanhThuGio = g.Sum(x => x.TienGioChoi),
                    DoanhThuDichVu = g.Sum(x => x.TienDichVu),
                    TongCong = g.Sum(x => x.TongThanhToan)
                })
                .OrderByDescending(x => x.TongCong)
                .ToList();

            // 4. Phân bố lượt khách theo khung giờ (Sáng 08h-12h, Chiều 12h-18h, Tối 18h-24h)
            int sangCount = 0, chieuCount = 0, toiCount = 0;
            decimal sangRev = 0, chieuRev = 0, toiRev = 0;
            foreach (var inv in invoices)
            {
                int h = inv.GioBatDau.Hour;
                if (h >= 8 && h < 12)
                {
                    sangCount++;
                    sangRev += inv.TongThanhToan;
                }
                else if (h >= 12 && h < 18)
                {
                    chieuCount++;
                    chieuRev += inv.TongThanhToan;
                }
                else
                {
                    toiCount++;
                    toiRev += inv.TongThanhToan;
                }
            }

            var timeSlots = new List<TimeSlotStatDTO>
            {
                new() { KhungGio = "Sáng (08h-12h)", SoLuotMo = sangCount, DoanhThu = sangRev },
                new() { KhungGio = "Chiều (12h-18h)", SoLuotMo = chieuCount, DoanhThu = chieuRev },
                new() { KhungGio = "Tối - Giờ vàng (18h-24h)", SoLuotMo = toiCount, DoanhThu = toiRev }
            };

            return (kpi, dailyList, typeRevs, perfList, timeSlots);
        }

        public List<TopServiceDTO> GetTopSellingServices(DateTime fromDate, DateTime toDate, int topCount = 5) =>
            _dal.GetTopSellingServices(fromDate, toDate, topCount);

        public List<LowStockItemDTO> GetLowStockItems(int threshold = 10) =>
            _dal.GetLowStockItems(threshold);

        public void ExportRevenueCsv(string filePath, List<TablePerformanceDTO> performances)
        {
            var sb = new StringBuilder();
            sb.AppendLine("MaBan,TenBan,LoaiBan,SoLuotMo,TongGioChoi,DoanhThuGio,DoanhThuDichVu,TongCong");
            foreach (var p in performances)
            {
                sb.AppendLine($"{p.MaBan},\"{p.TenBan}\",\"{p.LoaiBan}\",{p.SoLuotMo},{p.TongGioChoi:0.0},{p.DoanhThuGio:0},{p.DoanhThuDichVu:0},{p.TongCong:0}");
            }
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        public void ExportLowStockCsv(string filePath, List<LowStockItemDTO> items)
        {
            var sb = new StringBuilder();
            sb.AppendLine("MaDV,TenDichVu,NhomHang,DonGiaBan,TonKhoHienTai,DinhMucToiThieu,SoLuongDeXuatNhap,TrangThaiCanhBao");
            foreach (var it in items)
            {
                sb.AppendLine($"DV{it.MaDV:00},\"{it.TenDV}\",\"{it.LoaiDV}\",{it.DonGia:0},{it.TonKho},{it.DinhMucToiThieu},{it.SoLuongDeXuatNhap},\"{it.TrangThaiCanhBao}\"");
            }
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }
    }
}
