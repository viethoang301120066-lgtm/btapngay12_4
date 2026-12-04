using System.Data;
using BilliardsClub.DTO;

namespace BilliardsClub.DAL
{
    /// <summary>
    /// Kho dữ liệu In-Memory dùng DataTable mô phỏng đồng bộ 1:1 với BilliardsDB (Database/ScriptDB.sql),
    /// hỗ trợ đầy đủ transaction rollback khi chưa gắn SQL Server.
    /// </summary>
    internal static class InMemoryBilliardsStore
    {
        public static readonly object SyncLock = new();
        public static List<BanBidaDTO> BanBidas { get; private set; } = new();
        public static List<MenuDichVuDTO> MenuDichVus { get; private set; } = new();
        public static List<HoaDonDTO> HoaDons { get; private set; } = new();
        public static List<ChiTietHoaDonDTO> ChiTietHoaDons { get; private set; } = new();

        private static int _nextMaBan = 1;
        private static int _nextMaDV = 1;
        private static int _nextMaHD = 1;

        static InMemoryBilliardsStore()
        {
            Seed();
        }

        public static int NextMaBan() => _nextMaBan++;
        public static int NextMaDV() => _nextMaDV++;
        public static int NextMaHD() => _nextMaHD++;

        public static void Seed()
        {
            lock (SyncLock)
            {
                BanBidas = new List<BanBidaDTO>
                {
                    new() { MaBan = 1, TenBan = "Bàn Lỗ 01",          LoaiBan = "Pool (Lỗ)",     GiaTheoGio = 60000m,  TrangThai = "Đang chơi" },
                    new() { MaBan = 2, TenBan = "Bàn Lỗ 02",          LoaiBan = "Pool (Lỗ)",     GiaTheoGio = 60000m,  TrangThai = "Trống" },
                    new() { MaBan = 3, TenBan = "Bàn Lỗ 03",          LoaiBan = "Pool (Lỗ)",     GiaTheoGio = 60000m,  TrangThai = "Đang chơi" },
                    new() { MaBan = 4, TenBan = "Bàn Lỗ 04",          LoaiBan = "Pool (Lỗ)",     GiaTheoGio = 60000m,  TrangThai = "Trống" },
                    new() { MaBan = 5, TenBan = "Bàn Carom 01",       LoaiBan = "Carom (Phăng)", GiaTheoGio = 80000m,  TrangThai = "Đang chơi" },
                    new() { MaBan = 6, TenBan = "Bàn Carom 02",       LoaiBan = "Carom (Phăng)", GiaTheoGio = 80000m,  TrangThai = "Trống" },
                    new() { MaBan = 7, TenBan = "Bàn Carom 03",       LoaiBan = "Carom (Phăng)", GiaTheoGio = 80000m,  TrangThai = "Bảo trì" },
                    new() { MaBan = 8, TenBan = "Bàn Snooker VIP 01", LoaiBan = "Snooker",       GiaTheoGio = 120000m, TrangThai = "Trống" },
                    new() { MaBan = 9, TenBan = "Bàn Snooker VIP 02", LoaiBan = "Snooker",       GiaTheoGio = 120000m, TrangThai = "Trống" }
                };
                _nextMaBan = 10;

                MenuDichVus = new List<MenuDichVuDTO>
                {
                    new() { MaDV = 1,  TenDV = "Nước tăng lực Sting Dâu",     LoaiDV = "Đồ uống",  DonGia = 15000m, TonKho = 4 },
                    new() { MaDV = 2,  TenDV = "Bò húc (RedBull Thái)",       LoaiDV = "Đồ uống",  DonGia = 18000m, TonKho = 7 },
                    new() { MaDV = 3,  TenDV = "Trà chanh mật ong",           LoaiDV = "Đồ uống",  DonGia = 20000m, TonKho = 35 },
                    new() { MaDV = 4,  TenDV = "Nước suối Aquafina",          LoaiDV = "Đồ uống",  DonGia = 10000m, TonKho = 48 },
                    new() { MaDV = 5,  TenDV = "Cà phê sữa đá",               LoaiDV = "Đồ uống",  DonGia = 25000m, TonKho = 22 },
                    new() { MaDV = 6,  TenDV = "Mì xào bò trứng",             LoaiDV = "Đồ ăn",    DonGia = 35000m, TonKho = 5 },
                    new() { MaDV = 7,  TenDV = "Khoai tây chiên lắc phô mai", LoaiDV = "Đồ ăn",    DonGia = 30000m, TonKho = 8 },
                    new() { MaDV = 8,  TenDV = "Xúc xích Đức nướng",          LoaiDV = "Đồ ăn",    DonGia = 25000m, TonKho = 9 },
                    new() { MaDV = 9,  TenDV = "Khô gà lá chanh",             LoaiDV = "Đồ ăn",    DonGia = 35000m, TonKho = 26 },
                    new() { MaDV = 10, TenDV = "Thuê gậy Carbon Pro",         LoaiDV = "Phụ kiện", DonGia = 50000m, TonKho = 12 },
                    new() { MaDV = 11, TenDV = "Găng tay thi đấu Bida",       LoaiDV = "Phụ kiện", DonGia = 20000m, TonKho = 30 },
                    new() { MaDV = 12, TenDV = "Phấn bida Master (lượt)",     LoaiDV = "Phụ kiện", DonGia = 10000m, TonKho = 50 }
                };
                _nextMaDV = 13;

                HoaDons = new List<HoaDonDTO>();
                ChiTietHoaDons = new List<ChiTietHoaDonDTO>();
                _nextMaHD = 1;

                DateTime today = DateTime.Today;

                void AddPaid(int maBan, int dayOffset, int startHour, double hours, decimal giamGia, params (int maDV, int sl)[] items)
                {
                    var ban = BanBidas.First(b => b.MaBan == maBan);
                    int maHD = NextMaHD();
                    DateTime start = today.AddDays(dayOffset).AddHours(startHour);
                    DateTime end = start.AddMinutes(hours * 60);
                    decimal tienGio = Math.Round((decimal)hours * ban.GiaTheoGio, 0);
                    decimal tienDV = 0;

                    foreach (var (maDV, sl) in items)
                    {
                        var dv = MenuDichVus.First(m => m.MaDV == maDV);
                        tienDV += dv.DonGia * sl;
                        ChiTietHoaDons.Add(new ChiTietHoaDonDTO
                        {
                            MaHD = maHD,
                            MaDV = dv.MaDV,
                            TenDV = dv.TenDV,
                            LoaiDV = dv.LoaiDV,
                            SoLuong = sl,
                            DonGia = dv.DonGia
                        });
                    }

                    HoaDons.Add(new HoaDonDTO
                    {
                        MaHD = maHD,
                        MaBan = ban.MaBan,
                        TenBan = ban.TenBan,
                        LoaiBan = ban.LoaiBan,
                        GiaTheoGio = ban.GiaTheoGio,
                        GioBatDau = start,
                        GioKetThuc = end,
                        TienGioChoi = tienGio,
                        TienDichVu = tienDV,
                        GiamGia = giamGia,
                        TrangThai = true
                    });
                }

                // 7 ngày dữ liệu doanh thu phong phú phủ đủ Sáng (08h-12h), Chiều (12h-18h), Tối (18h-24h)
                AddPaid(1, -6,  9, 2.0,     0, (1, 4), (3, 2), (6, 1));
                AddPaid(5, -6, 14, 3.0, 20000, (1, 5), (6, 2), (2, 2));
                AddPaid(8, -6, 19, 3.0, 30000, (2, 4), (6, 2), (10, 1), (4, 2));
                AddPaid(2, -6, 20, 2.5,     0, (1, 3), (7, 2));

                AddPaid(2, -5, 10, 2.0,     0, (1, 4), (5, 2));
                AddPaid(3, -5, 15, 3.0,     0, (1, 5), (7, 2), (4, 2));
                AddPaid(6, -5, 19, 3.0, 15000, (2, 5), (6, 3));
                AddPaid(9, -5, 20, 3.0, 25000, (1, 6), (6, 3), (10, 1), (5, 2));

                AddPaid(1, -4, 13, 3.0,     0, (1, 5), (3, 4));
                AddPaid(4, -4, 19, 3.0, 10000, (2, 4), (7, 2), (1, 3));
                AddPaid(5, -4, 20, 3.0,     0, (1, 5), (6, 2), (10, 1));
                AddPaid(8, -4, 21, 2.5,     0, (2, 3), (6, 2), (8, 2));

                AddPaid(2, -3,  9, 2.0,     0, (3, 3), (1, 4));
                AddPaid(5, -3, 15, 3.0, 20000, (1, 5), (6, 3), (7, 2));
                AddPaid(8, -3, 19, 3.0,     0, (2, 5), (6, 2), (10, 1), (7, 2));
                AddPaid(3, -3, 20, 3.0,     0, (1, 6), (3, 4), (8, 2));

                AddPaid(1, -2, 14, 3.0,     0, (1, 5), (5, 4));
                AddPaid(6, -2, 18, 3.5, 15000, (2, 6), (6, 3), (1, 4));
                AddPaid(8, -2, 19, 4.0, 40000, (1, 7), (6, 3), (10, 2), (4, 3));
                AddPaid(4, -2, 20, 2.5,     0, (2, 4), (7, 2));

                AddPaid(2, -1, 10, 2.0,     0, (1, 4), (6, 2));
                AddPaid(4, -1, 15, 3.0,     0, (3, 4), (7, 3));
                AddPaid(5, -1, 19, 3.5, 20000, (2, 6), (6, 3), (7, 2));
                AddPaid(9, -1, 20, 3.5, 30000, (1, 8), (6, 3), (10, 2));
                AddPaid(1, -1, 21, 2.5,     0, (1, 5), (2, 3), (8, 2));

                AddPaid(2,  0,  9, 2.0,     0, (1, 4), (5, 2), (6, 1));
                AddPaid(6,  0, 13, 2.5,     0, (2, 4), (6, 2), (3, 2));
                AddPaid(8,  0, 18, 2.0,     0, (1, 4), (6, 2), (10, 1));

                // 3 hóa đơn đang mở (TrangThai = false)
                void AddOpen(int maBan, int minutesAgo, params (int maDV, int sl)[] items)
                {
                    var ban = BanBidas.First(b => b.MaBan == maBan);
                    int maHD = NextMaHD();
                    decimal tienDV = 0;
                    foreach (var (maDV, sl) in items)
                    {
                        var dv = MenuDichVus.First(m => m.MaDV == maDV);
                        tienDV += dv.DonGia * sl;
                        ChiTietHoaDons.Add(new ChiTietHoaDonDTO
                        {
                            MaHD = maHD,
                            MaDV = dv.MaDV,
                            TenDV = dv.TenDV,
                            LoaiDV = dv.LoaiDV,
                            SoLuong = sl,
                            DonGia = dv.DonGia
                        });
                    }
                    HoaDons.Add(new HoaDonDTO
                    {
                        MaHD = maHD,
                        MaBan = ban.MaBan,
                        TenBan = ban.TenBan,
                        LoaiBan = ban.LoaiBan,
                        GiaTheoGio = ban.GiaTheoGio,
                        GioBatDau = DateTime.Now.AddMinutes(-minutesAgo),
                        GioKetThuc = null,
                        TienGioChoi = 0,
                        TienDichVu = tienDV,
                        GiamGia = 0,
                        TrangThai = false
                    });
                }

                AddOpen(1,  82, (1, 3), (6, 2), (10, 1));
                AddOpen(3,  47, (2, 2), (5, 2));
                AddOpen(5, 115, (2, 3), (7, 2), (11, 1), (4, 1));
            }
        }

        public static DataTable BuildOrderItemsDataTable(int maHD)
        {
            var dt = new DataTable("ChiTietHoaDon");
            dt.Columns.Add("MaHD", typeof(int));
            dt.Columns.Add("MaDV", typeof(int));
            dt.Columns.Add("TenDV", typeof(string));
            dt.Columns.Add("LoaiDV", typeof(string));
            dt.Columns.Add("SoLuong", typeof(int));
            dt.Columns.Add("DonGia", typeof(decimal));
            dt.Columns.Add("ThanhTien", typeof(decimal));

            lock (SyncLock)
            {
                foreach (var ct in ChiTietHoaDons.Where(c => c.MaHD == maHD))
                {
                    dt.Rows.Add(ct.MaHD, ct.MaDV, ct.TenDV, ct.LoaiDV, ct.SoLuong, ct.DonGia, ct.ThanhTien);
                }
            }
            return dt;
        }
    }
}
