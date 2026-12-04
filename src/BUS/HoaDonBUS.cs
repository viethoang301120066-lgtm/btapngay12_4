using System.Data;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new();
        private readonly MenuDichVuDAL _menuDal = new();

        public HoaDonDTO? GetOpenInvoiceByTable(int maBan) => _dal.GetOpenInvoiceByTable(maBan);

        public DataTable GetOrderDetailsDataTable(int maHD) => _dal.GetOrderDetailsDataTable(maHD);

        public (bool Success, int MaHD, string Message) OpenTable(BanBidaDTO ban)
        {
            if (ban.TrangThai == "Bảo trì")
                return (false, 0, $"Bàn '{ban.TenBan}' đang bảo trì, không thể mở bàn.");
            if (ban.TrangThai != "Trống")
                return (false, 0, $"Bàn '{ban.TenBan}' đang có khách chơi.");

            try
            {
                int maHD = _dal.OpenTable(ban.MaBan);
                return (true, maHD, $"Đã mở {ban.TenBan} (Hóa đơn #{maHD}). Bắt đầu tính giờ!");
            }
            catch (Exception ex)
            {
                return (false, 0, $"Lỗi mở bàn: {ex.Message}");
            }
        }

        public (bool Success, string Message) TransferTable(HoaDonDTO currentInvoice, BanBidaDTO targetTable)
        {
            if (targetTable.TrangThai != "Trống")
                return (false, $"Bàn đích '{targetTable.TenBan}' không trống.");
            if (targetTable.MaBan == currentInvoice.MaBan)
                return (false, "Bàn đích trùng với bàn hiện tại.");

            try
            {
                _dal.TransferTable(currentInvoice.MaHD, currentInvoice.MaBan, targetTable.MaBan);
                return (true, $"Đã chuyển hóa đơn #{currentInvoice.MaHD} từ {currentInvoice.TenBan} sang {targetTable.TenBan}.");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi chuyển bàn: {ex.Message}");
            }
        }

        public (bool Success, string Message) AddOrderItem(int maHD, MenuDichVuDTO selectedService, int addQty, DataTable currentOrderTable)
        {
            if (maHD <= 0) return (false, "Vui lòng chọn bàn đang chơi trước khi gọi món.");
            if (addQty <= 0) return (false, "Số lượng gọi phải lớn hơn 0.");

            var freshService = _menuDal.GetById(selectedService.MaDV) ?? selectedService;

            // Kiểm tra tồn kho đối với Đồ ăn và Đồ uống (Bỏ qua Phụ kiện)
            if (!freshService.LaPhuKien)
            {
                int existingQty = 0;
                foreach (DataRow row in currentOrderTable.Rows)
                {
                    if (Convert.ToInt32(row["MaDV"]) == freshService.MaDV)
                    {
                        existingQty = Convert.ToInt32(row["SoLuong"]);
                        break;
                    }
                }

                if (existingQty + addQty > freshService.TonKho)
                {
                    return (false,
                        $"Không đủ tồn kho cho '{freshService.TenDV}'!\n" +
                        $"- Tồn kho hiện tại: {freshService.TonKho}\n" +
                        $"- Đã gọi trong hóa đơn: {existingQty}\n" +
                        $"- Số lượng gọi thêm: {addQty}");
                }
            }

            try
            {
                _dal.AddOrIncrementOrderItem(maHD, freshService, addQty);
                return (true, $"Đã thêm {addQty} x {freshService.TenDV} vào hóa đơn #{maHD}.");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi thêm món: {ex.Message}");
            }
        }

        public (bool Success, string Message) DecrementOrRemoveItem(int maHD, int maDV, bool removeAll)
        {
            try
            {
                _dal.DecrementOrRemoveOrderItem(maHD, maDV, removeAll);
                return (true, removeAll ? "Đã xóa món khỏi hóa đơn." : "Đã giảm số lượng món.");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi cập nhật hóa đơn: {ex.Message}");
            }
        }

        /// <summary>
        /// Quy tắc tính tiền giờ chơi:
        /// - round15MinBlock = true: Làm tròn lên theo block 15 phút (tối thiểu 15 phút = 0.25 giờ).
        /// - round15MinBlock = false: Tính chính xác theo từng phút (tối thiểu 1 phút).
        /// </summary>
        public (double TotalMinutes, double BilledHours, decimal TienGioChoi) CalculatePlayTimeCharge(
            DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio, bool round15MinBlock)
        {
            double totalMinutes = Math.Max(1.0, (gioKetThuc - gioBatDau).TotalMinutes);
            double billedHours = round15MinBlock
                ? Math.Ceiling(totalMinutes / 15.0) * 0.25
                : totalMinutes / 60.0;

            decimal tienGio = Math.Round((decimal)billedHours * giaTheoGio, 0);
            return (totalMinutes, billedHours, tienGio);
        }

        public (bool Success, string Message) Checkout(
            HoaDonDTO invoice, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            if (giamGia < 0)
                return (false, "Số tiền giảm giá không được âm.");
            decimal gross = tienGioChoi + tienDichVu;
            if (giamGia > gross)
                giamGia = gross;

            try
            {
                _dal.CheckoutWithTransaction(invoice.MaHD, invoice.MaBan, gioKetThuc, tienGioChoi, tienDichVu, giamGia);
                decimal net = gross - giamGia;
                return (true,
                    $"Thanh toán thành công Hóa đơn #{invoice.MaHD} ({invoice.TenBan})!\n" +
                    $"- Tiền giờ chơi: {tienGioChoi:N0} VNĐ\n" +
                    $"- Tiền dịch vụ: {tienDichVu:N0} VNĐ\n" +
                    $"- Giảm giá: -{giamGia:N0} VNĐ\n" +
                    $"- TỔNG THANH TOÁN: {net:N0} VNĐ\n\n" +
                    $"Đã trừ tồn kho đồ ăn/đồ uống (giữ nguyên kho phụ kiện) và trả bàn về trạng thái Trống.");
            }
            catch (Exception ex)
            {
                return (false, $"Giao dịch thanh toán thất bại và đã Rollback an toàn:\n{ex.Message}");
            }
        }
    }
}
