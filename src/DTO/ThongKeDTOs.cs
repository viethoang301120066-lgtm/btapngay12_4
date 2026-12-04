namespace BilliardsClub.DTO
{
    public class KpiSummaryDTO
    {
        public decimal TongDoanhThu { get; set; }
        public decimal TongTienGio { get; set; }
        public decimal TongTienDichVu { get; set; }
        public decimal TongGiamGia { get; set; }
        public int TongLuotKhach { get; set; }

        public decimal TyTrongTienGio => TongDoanhThu > 0 ? Math.Round(TongTienGio * 100m / (TongTienGio + TongTienDichVu), 1) : 0;
        public decimal TyTrongDichVu => TongDoanhThu > 0 ? Math.Round(TongTienDichVu * 100m / (TongTienGio + TongTienDichVu), 1) : 0;
        public decimal TrungBinhHoaDon => TongLuotKhach > 0 ? Math.Round(TongDoanhThu / TongLuotKhach, 0) : 0;
    }

    public class DailyRevenueDTO
    {
        public DateTime Ngay { get; set; }
        public decimal TienGioChoi { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal GiamGia { get; set; }
        public decimal TongDoanhThu => Math.Max(0, TienGioChoi + TienDichVu - GiamGia);
        public int SoHoaDon { get; set; }
    }

    public class TableTypeRevenueDTO
    {
        public string LoaiBan { get; set; } = string.Empty;
        public int SoBan { get; set; }
        public decimal DoanhThu { get; set; }
        public decimal TyTrongPhanTram { get; set; }
    }

    public class TablePerformanceDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string LoaiBan { get; set; } = string.Empty;
        public int SoLuotMo { get; set; }
        public double TongGioChoi { get; set; }
        public decimal DoanhThuGio { get; set; }
        public decimal DoanhThuDichVu { get; set; }
        public decimal TongCong { get; set; }
    }

    public class TimeSlotStatDTO
    {
        public string KhungGio { get; set; } = string.Empty;
        public int SoLuotMo { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class TopServiceDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; } = string.Empty;
        public string LoaiDV { get; set; } = string.Empty;
        public int TongSoLuongBan { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public class LowStockItemDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; } = string.Empty;
        public string LoaiDV { get; set; } = string.Empty;
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }
        public int DinhMucToiThieu { get; set; } = 10;
        public string TrangThaiCanhBao => TonKho <= 5 ? "NGUY HIỂM - CẦN NHẬP GẤP" : "SẮP HẾT HÀNG";
        public int SoLuongDeXuatNhap => Math.Max(20, 30 - TonKho);
    }
}
