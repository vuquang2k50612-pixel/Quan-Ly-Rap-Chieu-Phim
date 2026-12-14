using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Business.Repositories;
using QuanLyRapPhim.Models;
using System;
using System.Linq;

namespace QuanLyRapPhim.Business
{
    public class SuatChieuService : ISuatChieuService
    {
        private readonly ISuatChieuRepository _repo;

        public SuatChieuService()
        {
        }

        public SuatChieuService(ISuatChieuRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        private ISuatChieuRepository RequireRepo()
        {
            if (_repo == null)
                throw new InvalidOperationException("Chưa khởi tạo ISuatChieuRepository cho SuatChieuService.");
            return _repo;
        }

        public bool KiemTraTrungGioChieu(int idPhim, int idPhong, DateTime gioChieu)
        {
            var repo = RequireRepo();
            int thoiLuongMoi = repo.GetThoiLuongPhim(idPhim) ?? 120;
            var dsSuatChieu = repo.GetSuatChieuByPhong(idPhong);

            if (dsSuatChieu == null || dsSuatChieu.Count == 0)
                return false;

            DateTime ketThucMoi = gioChieu.AddMinutes(thoiLuongMoi);

            return dsSuatChieu.Any(s =>
            {
                if (!s.GioChieu.HasValue)
                    return false;

                int thoiLuongCu = (s.QLDanh_Sach_Phim != null && s.QLDanh_Sach_Phim.ThoiLuong.HasValue)
                    ? s.QLDanh_Sach_Phim.ThoiLuong.Value
                    : (s.ID_Phim.HasValue ? (repo.GetThoiLuongPhim(s.ID_Phim.Value) ?? 120) : 120);

                DateTime ketThucCu = s.GioChieu.Value.AddMinutes(thoiLuongCu);
                return gioChieu < ketThucCu && ketThucMoi > s.GioChieu.Value;
            });
        }

        public (bool Success, string Message) ThemSuatChieu(int idPhim, int idPhong, DateTime gioChieu, decimal gia)
        {
            if (gia <= 0)
                return (false, "Giá vé phải lớn hơn 0!");

            if (KiemTraTrungGioChieu(idPhim, idPhong, gioChieu))
                return (false, "Suất chiếu bị trùng giờ trong cùng phòng chiếu!");

            var repo = RequireRepo();
            var sc = new SuatChieu
            {
                ID_Phim = idPhim,
                ID_Phong = idPhong,
                GioChieu = gioChieu,
                Gia = gia
            };

            repo.Add(sc);
            repo.SaveChanges();
            return (true, "Thêm suất chiếu thành công!");
        }

        public (bool Success, string Message) XoaSuatChieu(int id)
        {
            var repo = RequireRepo();
            var sc = repo.GetById(id);
            if (sc == null)
                return (false, "Không tìm thấy suất chiếu!");

            if (repo.HasTickets(id))
                return (false, "Không thể xóa vì đã có khách đặt vé");

            repo.Delete(sc);
            repo.SaveChanges();
            return (true, "Xóa suất chiếu thành công!");
        }

        public bool KiemTraTrungGioChieu(DataClasses1DataContext db, int idPhim, int idPhong, DateTime gioChieu)
        {
            return new SuatChieuService(new SuatChieuRepository(db)).KiemTraTrungGioChieu(idPhim, idPhong, gioChieu);
        }

        public (bool Success, string Message) ThemSuatChieu(DataClasses1DataContext db, int idPhim, int idPhong, DateTime gioChieu, decimal gia)
        {
            return new SuatChieuService(new SuatChieuRepository(db)).ThemSuatChieu(idPhim, idPhong, gioChieu, gia);
        }

        public (bool Success, string Message) XoaSuatChieu(DataClasses1DataContext db, int id)
        {
            return new SuatChieuService(new SuatChieuRepository(db)).XoaSuatChieu(id);
        }
    }
}
