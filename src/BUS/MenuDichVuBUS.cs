using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL _dal = new();

        public List<MenuDichVuDTO> GetAllServices() => _dal.GetAllServices();

        public MenuDichVuDTO? GetById(int maDV) => _dal.GetById(maDV);

        public (bool Success, string Message) AddService(MenuDichVuDTO item)
        {
            var check = Validate(item);
            if (!check.Success) return check;
            _dal.InsertService(item);
            return (true, $"Đã thêm dịch vụ '{item.TenDV}' thành công.");
        }

        public (bool Success, string Message) UpdateService(MenuDichVuDTO item)
        {
            if (item.MaDV <= 0) return (false, "Vui lòng chọn dịch vụ cần cập nhật.");
            var check = Validate(item);
            if (!check.Success) return check;
            _dal.UpdateService(item);
            return (true, $"Đã cập nhật dịch vụ '{item.TenDV}' thành công.");
        }

        public (bool Success, string Message) DeleteService(int maDV)
        {
            if (maDV <= 0) return (false, "Vui lòng chọn dịch vụ cần xóa.");
            try
            {
                _dal.DeleteService(maDV);
                return (true, "Đã xóa dịch vụ khỏi thực đơn.");
            }
            catch (Exception ex)
            {
                return (false, $"Không thể xóa dịch vụ: {ex.Message}");
            }
        }

        private static (bool Success, string Message) Validate(MenuDichVuDTO item)
        {
            if (string.IsNullOrWhiteSpace(item.TenDV))
                return (false, "Tên dịch vụ không được để trống.");
            if (item.DonGia < 0)
                return (false, "Đơn giá phải lớn hơn hoặc bằng 0.");
            if (item.TonKho < 0)
                return (false, "Số lượng tồn kho không được âm.");
            return (true, string.Empty);
        }
    }
}
