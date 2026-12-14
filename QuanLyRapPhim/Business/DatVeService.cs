using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Business.Repositories;
using QuanLyRapPhim.Models;
using QuanLyRapPhim.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyRapPhim.Business
{
    public class DatVeService : IDatVeService
    {
        private readonly IDatVeRepository _repo;

        public DatVeService()
        {
        }

        public DatVeService(IDatVeRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        private IDatVeRepository RequireRepo()
        {
            if (_repo == null)
                throw new InvalidOperationException("Chưa khởi tạo IDatVeRepository cho DatVeService.");
            return _repo;
        }

        public (bool Success, string Message) XacNhanThanhToan(
            int id,
            string gheChon,
            string tenDoAn,
            int soLuong,
            List<DoAnItem> doAnList,
            string tongTien,
            int idTK)
        {
            var gheList = (gheChon ?? string.Empty)
                .Split(',')
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct()
                .ToList();

            if (gheList.Count == 0)
                return (false, "Vui lòng chọn ít nhất một ghế!");

            var repo = RequireRepo();
            var suat = repo.GetSuatChieuById(id);
            if (suat == null)
                return (false, "Không tìm thấy suất chiếu!");

            int idPhong = suat.ID_Phong.HasValue ? suat.ID_Phong.Value : 0;

            // Kiểm tra tồn kho đồ ăn trước khi ghi vé để đảm bảo không thay đổi dữ liệu khi thiếu hàng
            var doAnToUpdate = new List<(QuanLyDoAn DoAn, int SoLuongMua)>();
            if (doAnList != null)
            {
                foreach (var item in doAnList)
                {
                    if (item.soLuong <= 0)
                        return (false, "Số lượng món ăn không hợp lệ!");

                    var doAn = repo.GetDoAnById(item.id);
                    if (doAn == null)
                        return (false, "Không tìm thấy món ăn!");

                    if (doAn.SoLuong < item.soLuong)
                        return (false, "Món ăn không đủ số lượng!");

                    doAnToUpdate.Add((doAn, item.soLuong));
                }
            }

            var gheIds = new List<(string SoGhe, int IdGhe)>();
            foreach (var ghe in gheList)
            {
                var idGhe = repo.GetGheId(ghe, idPhong);
                if (idGhe <= 0)
                    return (false, $"Ghế {ghe} không tồn tại trong phòng chiếu!");

                gheIds.Add((ghe, idGhe));
            }

            foreach (var gheItem in gheIds)
            {
                if (!repo.HasTicketForSeat(id, gheItem.IdGhe))
                {
                    repo.AddVe(new Ve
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

            foreach (var entry in doAnToUpdate)
            {
                entry.DoAn.SoLuong -= entry.SoLuongMua;
                if (entry.DoAn.SoLuong <= 0)
                {
                    entry.DoAn.SoLuong = 0;
                    entry.DoAn.TrangThai = "Hết hàng";
                }
                else
                {
                    entry.DoAn.TrangThai = "Còn hàng";
                }
            }

            repo.SaveChanges();
            return (true, "Thanh toán thành công!");
        }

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
            return new DatVeService(new DatVeRepository(db))
                .XacNhanThanhToan(id, gheChon, tenDoAn, soLuong, doAnList, tongTien, idTK);
        }
    }
}
