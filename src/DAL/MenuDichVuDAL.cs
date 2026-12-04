using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> GetAllServices()
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    return InMemoryBilliardsStore.MenuDichVus.Select(m => new MenuDichVuDTO
                    {
                        MaDV = m.MaDV,
                        TenDV = m.TenDV,
                        LoaiDV = m.LoaiDV,
                        DonGia = m.DonGia,
                        TonKho = m.TonKho
                    }).OrderBy(m => m.MaDV).ToList();
                }
            }

            const string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM dbo.MenuDichVu ORDER BY MaDV;";
            var list = new List<MenuDichVuDTO>();
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new MenuDichVuDTO
                {
                    MaDV = rdr.GetInt32(0),
                    TenDV = rdr.GetString(1),
                    LoaiDV = rdr.GetString(2),
                    DonGia = rdr.GetDecimal(3),
                    TonKho = rdr.GetInt32(4)
                });
            }
            return list;
        }

        public MenuDichVuDTO? GetById(int maDV)
        {
            return GetAllServices().FirstOrDefault(m => m.MaDV == maDV);
        }

        public void InsertService(MenuDichVuDTO item)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    item.MaDV = InMemoryBilliardsStore.NextMaDV();
                    InMemoryBilliardsStore.MenuDichVus.Add(new MenuDichVuDTO
                    {
                        MaDV = item.MaDV,
                        TenDV = item.TenDV,
                        LoaiDV = item.LoaiDV,
                        DonGia = item.DonGia,
                        TonKho = item.TonKho
                    });
                }
                return;
            }

            const string sql = @"
                INSERT INTO dbo.MenuDichVu (TenDV, LoaiDV, DonGia, TonKho)
                VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho);";
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenDV", item.TenDV);
            cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV);
            cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
            cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateService(MenuDichVuDTO item)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    var existing = InMemoryBilliardsStore.MenuDichVus.FirstOrDefault(m => m.MaDV == item.MaDV);
                    if (existing != null)
                    {
                        existing.TenDV = item.TenDV;
                        existing.LoaiDV = item.LoaiDV;
                        existing.DonGia = item.DonGia;
                        existing.TonKho = item.TonKho;
                    }
                }
                return;
            }

            const string sql = @"
                UPDATE dbo.MenuDichVu
                SET TenDV = @TenDV, LoaiDV = @LoaiDV, DonGia = @DonGia, TonKho = @TonKho
                WHERE MaDV = @MaDV;";
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenDV", item.TenDV);
            cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV);
            cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
            cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
            cmd.Parameters.AddWithValue("@MaDV", item.MaDV);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteService(int maDV)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    if (InMemoryBilliardsStore.ChiTietHoaDons.Any(c => c.MaDV == maDV))
                        throw new InvalidOperationException("Không thể xóa dịch vụ đã phát sinh trong hóa đơn.");
                    InMemoryBilliardsStore.MenuDichVus.RemoveAll(m => m.MaDV == maDV);
                }
                return;
            }

            const string sql = "DELETE FROM dbo.MenuDichVu WHERE MaDV = @MaDV;";
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaDV", maDV);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
