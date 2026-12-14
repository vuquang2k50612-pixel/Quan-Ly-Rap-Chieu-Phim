using QuanLyRapPhim.Models;
using QuanLyRapPhim.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyRapPhim.Business
{
    public class DatVeService
    {
        public (bool Success, string Message) XacNhanThanhToan(
            DataClasses1DataContext db,
            int id,
            string gheChon,
            string tenDoAn,
            int soLuong,
            List<DoAnItem> doAnList,
            string tongTien,
            int idTK)
        {
            var gheList = (gheChon ?? "").Split(',').Select(x => x.Trim()).Where(x => !string.IsNullOrEmpty(x)).ToList();
            if (gheList.Count == 0)
                return (false, "Vui lòng chọn ít nhất một ghế!");

            var suat = db.SuatChieus.FirstOrDefault(s => s.ID_SuatChieu == id);
            if (suat == null)
                return (false, "Không tìm thấy suất chiếu!");

            int idPhong = suat.ID_Phong ?? 0;

            var gheIds = new List<(string SoGhe, int IdGhe)>();
            foreach (var ghe in gheList)
            {
                var idGhe = db.Ghes
                    .Where(g => g.So_Ghe == ghe && g.ID_Phong == idPhong)
                    .Select(g => g.ID_Ghe)
                    .FirstOrDefault();

                if (idGhe <= 0)
                    return (false, $"Ghế {ghe} không tồn tại trong phòng chiếu!");

                gheIds.Add((ghe, idGhe));
            }

            // Kiểm tra tồn kho đồ ăn trước khi thay đổi dữ liệu trong DataContext
            var doAnUpdates = new List<(QuanLyDoAn DoAn, int SoLuongMua)>();
            if (doAnList != null)
            {
                foreach (var item in doAnList)
                {
                    if (item.soLuong <= 0)
                        return (false, "Số lượng món ăn không hợp lệ!");

                    var doAn = db.QuanLyDoAns.FirstOrDefault(d => d.ID == item.id);
                    if (doAn == null)
                        return (false, "Không tìm thấy món ăn!");

                    if (doAn.SoLuong < item.soLuong)
                        return (false, "Món ăn không đủ số lượng!");

                    doAnUpdates.Add((doAn, item.soLuong));
                }
            }

            foreach (var gheItem in gheIds)
            {
                if (!db.Ves.Any(v => v.ID_SuatChieu == id && v.ID_Ghe == gheItem.IdGhe))
                {
                    db.Ves.InsertOnSubmit(new Ve
                    {
                        ID_SuatChieu = id,
                        ID_Ghe = gheItem.IdGhe,
                        So_Ghe = gheItem.SoGhe,
                        TenDoAn = tenDoAn,
                        SoLuongDoAn = soLuong,
                        TongTien = tongTien,
                        ID_TK = idTK,
                        TrangThai = 2
                    });
                }
            }

            foreach (var entry in doAnUpdates)
            {
                entry.DoAn.SoLuong -= entry.SoLuongMua;
                if (entry.DoAn.SoLuong == 0)
                {
                    entry.DoAn.SoLuong = 0;
                    entry.DoAn.TrangThai = "Hết hàng";
                }
                else
                {
                    entry.DoAn.TrangThai = "Còn hàng";
                }
            }

            db.SubmitChanges();
            return (true, "Thanh toán thành công!");
        }
    }
}
