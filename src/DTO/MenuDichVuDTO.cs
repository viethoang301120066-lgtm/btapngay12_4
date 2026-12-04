namespace BilliardsClub.DTO
{
    public class MenuDichVuDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; } = string.Empty;
        public string LoaiDV { get; set; } = "Đồ uống"; // Đồ uống | Đồ ăn | Phụ kiện
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }

        public bool LaPhuKien => string.Equals(LoaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase);

        public string DisplayText => LaPhuKien
            ? $"{TenDV} ({DonGia:N0} đ | Phụ kiện)"
            : $"{TenDV} ({DonGia:N0} đ | Tồn: {TonKho})";

        public override string ToString() => DisplayText;
    }
}
