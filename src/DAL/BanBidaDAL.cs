using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> GetAllTables()
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    return InMemoryBilliardsStore.BanBidas.Select(b =>
                    {
                        var openHd = InMemoryBilliardsStore.HoaDons
                            .FirstOrDefault(h => h.MaBan == b.MaBan && !h.TrangThai);
                        return new BanBidaDTO
                        {
                            MaBan = b.MaBan,
                            TenBan = b.TenBan,
                            LoaiBan = b.LoaiBan,
                            GiaTheoGio = b.GiaTheoGio,
                            TrangThai = b.TrangThai,
                            MaHDHienTai = openHd?.MaHD,
                            GioBatDauHienTai = openHd?.GioBatDau
                        };
                    }).OrderBy(b => b.MaBan).ToList();
                }
            }

            const string sql = @"
                SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai,
                       hd.MaHD, hd.GioBatDau
                FROM dbo.BanBida b
                LEFT JOIN dbo.HoaDon hd ON hd.MaBan = b.MaBan AND hd.TrangThai = 0
                ORDER BY b.MaBan;";

            var list = new List<BanBidaDTO>();
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                list.Add(new BanBidaDTO
                {
                    MaBan = rdr.GetInt32(0),
                    TenBan = rdr.GetString(1),
                    LoaiBan = rdr.GetString(2),
                    GiaTheoGio = rdr.GetDecimal(3),
                    TrangThai = rdr.GetString(4),
                    MaHDHienTai = rdr.IsDBNull(5) ? null : rdr.GetInt32(5),
                    GioBatDauHienTai = rdr.IsDBNull(6) ? null : rdr.GetDateTime(6)
                });
            }
            return list;
        }

        public void UpdateTableStatus(int maBan, string trangThai)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    var ban = InMemoryBilliardsStore.BanBidas.FirstOrDefault(b => b.MaBan == maBan);
                    if (ban != null) ban.TrangThai = trangThai;
                }
                return;
            }

            const string sql = "UPDATE dbo.BanBida SET TrangThai = @TrangThai WHERE MaBan = @MaBan;";
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TrangThai", trangThai);
            cmd.Parameters.AddWithValue("@MaBan", maBan);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
