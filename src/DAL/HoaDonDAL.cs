using System.Data;
using BilliardsClub.DTO;
using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class HoaDonDAL
    {
        public HoaDonDTO? GetOpenInvoiceByTable(int maBan)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    var hd = InMemoryBilliardsStore.HoaDons.FirstOrDefault(h => h.MaBan == maBan && !h.TrangThai);
                    if (hd == null) return null;
                    var ban = InMemoryBilliardsStore.BanBidas.First(b => b.MaBan == maBan);
                    decimal tienDV = InMemoryBilliardsStore.ChiTietHoaDons
                        .Where(c => c.MaHD == hd.MaHD)
                        .Sum(c => c.ThanhTien);
                    hd.TienDichVu = tienDV;
                    return new HoaDonDTO
                    {
                        MaHD = hd.MaHD,
                        MaBan = hd.MaBan,
                        TenBan = ban.TenBan,
                        LoaiBan = ban.LoaiBan,
                        GiaTheoGio = ban.GiaTheoGio,
                        GioBatDau = hd.GioBatDau,
                        GioKetThuc = hd.GioKetThuc,
                        TienGioChoi = hd.TienGioChoi,
                        TienDichVu = tienDV,
                        GiamGia = hd.GiamGia,
                        TrangThai = hd.TrangThai
                    };
                }
            }

            const string sql = @"
                SELECT TOP 1 hd.MaHD, hd.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio,
                       hd.GioBatDau, hd.GioKetThuc, hd.TienGioChoi,
                       ISNULL((SELECT SUM(ct.SoLuong * ct.DonGia) FROM dbo.ChiTietHoaDon ct WHERE ct.MaHD = hd.MaHD), 0) AS TienDichVu,
                       hd.GiamGia, hd.TrangThai
                FROM dbo.HoaDon hd
                INNER JOIN dbo.BanBida b ON b.MaBan = hd.MaBan
                WHERE hd.MaBan = @MaBan AND hd.TrangThai = 0;";

            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBan", maBan);
            conn.Open();
            using var rdr = cmd.ExecuteReader();
            if (!rdr.Read()) return null;

            return new HoaDonDTO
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
            };
        }

        /// <summary>
        /// Mô hình ngắt kết nối (Disconnected Model): dùng SqlDataAdapter đổ dữ liệu ChiTietHoaDon vào DataTable để gắn lên DataGridView.
        /// </summary>
        public DataTable GetOrderDetailsDataTable(int maHD)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                return InMemoryBilliardsStore.BuildOrderItemsDataTable(maHD);
            }

            const string sql = @"
                SELECT ct.MaHD, ct.MaDV, dv.TenDV, dv.LoaiDV, ct.SoLuong, ct.DonGia,
                       CAST(ct.SoLuong * ct.DonGia AS DECIMAL(18,2)) AS ThanhTien
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.MenuDichVu dv ON dv.MaDV = ct.MaDV
                WHERE ct.MaHD = @MaHD
                ORDER BY dv.TenDV;";

            var dt = new DataTable("ChiTietHoaDon");
            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHD);
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        /// <summary>
        /// Mở bàn mới (SqlTransaction): Tạo HoaDon (GioBatDau = GETDATE(), TrangThai = 0) + Đổi BanBida.TrangThai = N'Đang chơi'.
        /// </summary>
        public int OpenTable(int maBan)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    var ban = InMemoryBilliardsStore.BanBidas.FirstOrDefault(b => b.MaBan == maBan)
                        ?? throw new InvalidOperationException("Không tìm thấy bàn.");
                    if (ban.TrangThai != "Trống")
                        throw new InvalidOperationException($"Bàn '{ban.TenBan}' hiện đang ở trạng thái '{ban.TrangThai}', không thể mở bàn.");

                    int maHD = InMemoryBilliardsStore.NextMaHD();
                    InMemoryBilliardsStore.HoaDons.Add(new HoaDonDTO
                    {
                        MaHD = maHD,
                        MaBan = ban.MaBan,
                        TenBan = ban.TenBan,
                        LoaiBan = ban.LoaiBan,
                        GiaTheoGio = ban.GiaTheoGio,
                        GioBatDau = DateTime.Now,
                        TrangThai = false
                    });
                    ban.TrangThai = "Đang chơi";
                    return maHD;
                }
            }

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                const string insertSql = @"
                    INSERT INTO dbo.HoaDon (MaBan, GioBatDau, TienGioChoi, TienDichVu, GiamGia, TrangThai)
                    VALUES (@MaBan, GETDATE(), 0, 0, 0, 0);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int maHD;
                using (var cmdInsert = new SqlCommand(insertSql, conn, tran))
                {
                    cmdInsert.Parameters.AddWithValue("@MaBan", maBan);
                    maHD = (int)cmdInsert.ExecuteScalar()!;
                }

                const string updateSql = "UPDATE dbo.BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan AND TrangThai = N'Trống';";
                using (var cmdUpdate = new SqlCommand(updateSql, conn, tran))
                {
                    cmdUpdate.Parameters.AddWithValue("@MaBan", maBan);
                    int affected = cmdUpdate.ExecuteNonQuery();
                    if (affected == 0)
                        throw new InvalidOperationException("Bàn không còn ở trạng thái Trống.");
                }

                tran.Commit();
                return maHD;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        /// <summary>
        /// Chuyển bàn (Nâng cao - SqlTransaction): Cập nhật HoaDon.MaBan sang bàn đích và đảo trạng thái 2 bàn.
        /// </summary>
        public void TransferTable(int maHD, int fromMaBan, int toMaBan)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    var fromBan = InMemoryBilliardsStore.BanBidas.First(b => b.MaBan == fromMaBan);
                    var toBan = InMemoryBilliardsStore.BanBidas.First(b => b.MaBan == toMaBan);
                    var hd = InMemoryBilliardsStore.HoaDons.First(h => h.MaHD == maHD && !h.TrangThai);

                    if (toBan.TrangThai != "Trống")
                        throw new InvalidOperationException($"Bàn đích '{toBan.TenBan}' không còn trống.");

                    hd.MaBan = toBan.MaBan;
                    hd.TenBan = toBan.TenBan;
                    hd.LoaiBan = toBan.LoaiBan;
                    hd.GiaTheoGio = toBan.GiaTheoGio;
                    fromBan.TrangThai = "Trống";
                    toBan.TrangThai = "Đang chơi";
                }
                return;
            }

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                using (var cmdTo = new SqlCommand("UPDATE dbo.BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @ToMaBan AND TrangThai = N'Trống';", conn, tran))
                {
                    cmdTo.Parameters.AddWithValue("@ToMaBan", toMaBan);
                    if (cmdTo.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Bàn đích không còn ở trạng thái Trống.");
                }

                using (var cmdHd = new SqlCommand("UPDATE dbo.HoaDon SET MaBan = @ToMaBan WHERE MaHD = @MaHD AND TrangThai = 0;", conn, tran))
                {
                    cmdHd.Parameters.AddWithValue("@ToMaBan", toMaBan);
                    cmdHd.Parameters.AddWithValue("@MaHD", maHD);
                    cmdHd.ExecuteNonQuery();
                }

                using (var cmdFrom = new SqlCommand("UPDATE dbo.BanBida SET TrangThai = N'Trống' WHERE MaBan = @FromMaBan;", conn, tran))
                {
                    cmdFrom.Parameters.AddWithValue("@FromMaBan", fromMaBan);
                    cmdFrom.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public void AddOrIncrementOrderItem(int maHD, MenuDichVuDTO service, int quantity)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    var existing = InMemoryBilliardsStore.ChiTietHoaDons
                        .FirstOrDefault(c => c.MaHD == maHD && c.MaDV == service.MaDV);
                    if (existing != null)
                    {
                        existing.SoLuong += quantity;
                    }
                    else
                    {
                        InMemoryBilliardsStore.ChiTietHoaDons.Add(new ChiTietHoaDonDTO
                        {
                            MaHD = maHD,
                            MaDV = service.MaDV,
                            TenDV = service.TenDV,
                            LoaiDV = service.LoaiDV,
                            SoLuong = quantity,
                            DonGia = service.DonGia
                        });
                    }
                    var hd = InMemoryBilliardsStore.HoaDons.FirstOrDefault(h => h.MaHD == maHD);
                    if (hd != null)
                    {
                        hd.TienDichVu = InMemoryBilliardsStore.ChiTietHoaDons
                            .Where(c => c.MaHD == maHD).Sum(c => c.ThanhTien);
                    }
                }
                return;
            }

            const string sql = @"
                IF EXISTS (SELECT 1 FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV)
                    UPDATE dbo.ChiTietHoaDon SET SoLuong = SoLuong + @SoLuong WHERE MaHD = @MaHD AND MaDV = @MaDV;
                ELSE
                    INSERT INTO dbo.ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@MaHD, @MaDV, @SoLuong, @DonGia);
                UPDATE dbo.HoaDon
                SET TienDichVu = ISNULL((SELECT SUM(SoLuong * DonGia) FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD), 0)
                WHERE MaHD = @MaHD;";

            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHD);
            cmd.Parameters.AddWithValue("@MaDV", service.MaDV);
            cmd.Parameters.AddWithValue("@SoLuong", quantity);
            cmd.Parameters.AddWithValue("@DonGia", service.DonGia);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void DecrementOrRemoveOrderItem(int maHD, int maDV, bool removeAll)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    var existing = InMemoryBilliardsStore.ChiTietHoaDons
                        .FirstOrDefault(c => c.MaHD == maHD && c.MaDV == maDV);
                    if (existing == null) return;

                    if (removeAll || existing.SoLuong <= 1)
                        InMemoryBilliardsStore.ChiTietHoaDons.Remove(existing);
                    else
                        existing.SoLuong -= 1;

                    var hd = InMemoryBilliardsStore.HoaDons.FirstOrDefault(h => h.MaHD == maHD);
                    if (hd != null)
                    {
                        hd.TienDichVu = InMemoryBilliardsStore.ChiTietHoaDons
                            .Where(c => c.MaHD == maHD).Sum(c => c.ThanhTien);
                    }
                }
                return;
            }

            const string sql = @"
                IF @RemoveAll = 1 OR EXISTS (SELECT 1 FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV AND SoLuong <= 1)
                    DELETE FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV;
                ELSE
                    UPDATE dbo.ChiTietHoaDon SET SoLuong = SoLuong - 1 WHERE MaHD = @MaHD AND MaDV = @MaDV;
                UPDATE dbo.HoaDon
                SET TienDichVu = ISNULL((SELECT SUM(SoLuong * DonGia) FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD), 0)
                WHERE MaHD = @MaHD;";

            using var conn = DBConnection.GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHD);
            cmd.Parameters.AddWithValue("@MaDV", maDV);
            cmd.Parameters.AddWithValue("@RemoveAll", removeAll ? 1 : 0);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Thực thi giao dịch Thanh Toán an toàn (SqlTransaction):
        /// 1. Cập nhật GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai = 1 trên HoaDon.
        /// 2. Duyệt ChiTietHoaDon -> trừ TonKho trên MenuDichVu (BỎ QUA nếu LoaiDV = N'Phụ kiện').
        /// 3. Cập nhật BanBida.TrangThai = N'Trống'.
        /// 4. Commit nếu toàn bộ thành công; Rollback nếu phát sinh bất kỳ lỗi nào.
        /// </summary>
        public void CheckoutWithTransaction(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            DBConnection.EnsureInitialized();
            if (!DBConnection.UseSqlServer)
            {
                lock (InMemoryBilliardsStore.SyncLock)
                {
                    // Snapshot để hỗ trợ rollback hoàn toàn nếu phát sinh lỗi tồn kho
                    var stockBackup = InMemoryBilliardsStore.MenuDichVus.ToDictionary(m => m.MaDV, m => m.TonKho);
                    try
                    {
                        var hd = InMemoryBilliardsStore.HoaDons.FirstOrDefault(h => h.MaHD == maHD && !h.TrangThai)
                            ?? throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã thanh toán.");
                        var ban = InMemoryBilliardsStore.BanBidas.First(b => b.MaBan == maBan);
                        var items = InMemoryBilliardsStore.ChiTietHoaDons.Where(c => c.MaHD == maHD).ToList();

                        // Bước 2: Kiểm tra & trừ kho cho Đồ ăn / Đồ uống (bỏ qua Phụ kiện)
                        foreach (var ct in items)
                        {
                            var menu = InMemoryBilliardsStore.MenuDichVus.First(m => m.MaDV == ct.MaDV);
                            if (menu.LaPhuKien) continue;

                            if (menu.TonKho < ct.SoLuong)
                                throw new InvalidOperationException(
                                    $"Mặt hàng '{menu.TenDV}' không đủ tồn kho (Tồn: {menu.TonKho}, Cần trừ: {ct.SoLuong}). Giao dịch đã được Rollback.");
                            menu.TonKho -= ct.SoLuong;
                        }

                        // Bước 1: Chốt hóa đơn
                        hd.GioKetThuc = gioKetThuc;
                        hd.TienGioChoi = tienGioChoi;
                        hd.TienDichVu = tienDichVu;
                        hd.GiamGia = giamGia;
                        hd.TrangThai = true;

                        // Bước 3: Trả bàn về Trống
                        ban.TrangThai = "Trống";
                    }
                    catch
                    {
                        // Rollback tồn kho
                        foreach (var kv in stockBackup)
                        {
                            var m = InMemoryBilliardsStore.MenuDichVus.FirstOrDefault(x => x.MaDV == kv.Key);
                            if (m != null) m.TonKho = kv.Value;
                        }
                        throw;
                    }
                }
                return;
            }

            using var conn = DBConnection.GetConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();
            try
            {
                // Bước 1: Cập nhật hóa đơn đã thanh toán
                const string updateInvoiceSql = @"
                    UPDATE dbo.HoaDon
                    SET GioKetThuc = @GioKetThuc,
                        TienGioChoi = @TienGioChoi,
                        TienDichVu = @TienDichVu,
                        GiamGia = @GiamGia,
                        TrangThai = 1
                    WHERE MaHD = @MaHD AND TrangThai = 0;";

                using (var cmdHd = new SqlCommand(updateInvoiceSql, conn, transaction))
                {
                    cmdHd.Parameters.AddWithValue("@GioKetThuc", gioKetThuc);
                    cmdHd.Parameters.AddWithValue("@TienGioChoi", tienGioChoi);
                    cmdHd.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                    cmdHd.Parameters.AddWithValue("@GiamGia", giamGia);
                    cmdHd.Parameters.AddWithValue("@MaHD", maHD);
                    if (cmdHd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã được thanh toán trước đó.");
                }

                // Bước 2: Đọc danh sách chi tiết hóa đơn & trừ tồn kho (bỏ qua LoaiDV = N'Phụ kiện')
                var orderItems = new List<(int MaDV, string TenDV, string LoaiDV, int SoLuong)>();
                const string selectItemsSql = @"
                    SELECT ct.MaDV, dv.TenDV, dv.LoaiDV, ct.SoLuong
                    FROM dbo.ChiTietHoaDon ct
                    INNER JOIN dbo.MenuDichVu dv ON dv.MaDV = ct.MaDV
                    WHERE ct.MaHD = @MaHD;";

                using (var cmdItems = new SqlCommand(selectItemsSql, conn, transaction))
                {
                    cmdItems.Parameters.AddWithValue("@MaHD", maHD);
                    using var rdr = cmdItems.ExecuteReader();
                    while (rdr.Read())
                    {
                        orderItems.Add((rdr.GetInt32(0), rdr.GetString(1), rdr.GetString(2), rdr.GetInt32(3)));
                    }
                }

                const string deductStockSql = @"
                    UPDATE dbo.MenuDichVu
                    SET TonKho = TonKho - @SoLuong
                    WHERE MaDV = @MaDV AND TonKho >= @SoLuong;";

                foreach (var item in orderItems)
                {
                    if (string.Equals(item.LoaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase))
                        continue; // Bỏ qua trừ tồn kho đối với Phụ kiện (thuê gậy, găng tay, phấn)

                    using var cmdStock = new SqlCommand(deductStockSql, conn, transaction);
                    cmdStock.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                    cmdStock.Parameters.AddWithValue("@MaDV", item.MaDV);
                    int updated = cmdStock.ExecuteNonQuery();
                    if (updated == 0)
                        throw new InvalidOperationException(
                            $"Không đủ tồn kho để trừ mặt hàng '{item.TenDV}' (SL cần trừ: {item.SoLuong}).");
                }

                // Bước 3: Cập nhật trạng thái bàn về Trống
                const string resetTableSql = "UPDATE dbo.BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan;";
                using (var cmdBan = new SqlCommand(resetTableSql, conn, transaction))
                {
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();
                }

                // Bước 4: Hoàn tất giao dịch
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
