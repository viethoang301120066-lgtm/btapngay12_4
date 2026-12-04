using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL _dal = new();

        public string GetDataSourceStatus()
        {
            DBConnection.EnsureInitialized();
            return DBConnection.DataSourceStatus;
        }

        public List<BanBidaDTO> GetAllTables() => _dal.GetAllTables();

        public List<BanBidaDTO> GetAvailableTables() =>
            _dal.GetAllTables().Where(b => b.TrangThai == "Trống").ToList();

        public (bool Success, string Message) ToggleMaintenance(BanBidaDTO ban)
        {
            if (ban.TrangThai == "Đang chơi")
                return (false, $"Bàn '{ban.TenBan}' đang có khách chơi, không thể chuyển sang Bảo trì.");

            string nextStatus = ban.TrangThai == "Bảo trì" ? "Trống" : "Bảo trì";
            _dal.UpdateTableStatus(ban.MaBan, nextStatus);
            return (true, $"Đã chuyển '{ban.TenBan}' sang trạng thái '{nextStatus}'.");
        }
    }
}
