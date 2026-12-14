using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Business.Repositories;
using QuanLyRapPhim.Models;
using System;

namespace QuanLyRapPhim.Business
{
    public class DoAnService : IDoAnService
    {
        private readonly IDoAnRepository _repo;

        public DoAnService()
        {
        }

        public DoAnService(IDoAnRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        private IDoAnRepository RequireRepo()
        {
            if (_repo == null)
                throw new InvalidOperationException("Chưa khởi tạo IDoAnRepository cho DoAnService.");
            return _repo;
        }

        public (bool Success, string Message) ThemDoAn(string ten, decimal gia, string mota, int soluong)
        {
            if (string.IsNullOrWhiteSpace(ten))
                return (false, "Tên đồ ăn không được để trống!");

            if (gia < 0)
                return (false, "Giá đồ ăn không hợp lệ!");

            if (soluong < 0)
                return (false, "Số lượng không hợp lệ!");

            var repo = RequireRepo();
            if (repo.ExistsByTen(ten))
                return (false, "Đồ ăn đã tồn tại!");

            var doAn = new QuanLyDoAn
            {
                TenDoAn = ten,
                Gia = gia,
                MoTa = mota,
                SoLuong = soluong,
                TrangThai = soluong > 0 ? "Còn hàng" : "Hết hàng"
            };

            repo.Add(doAn);
            repo.SaveChanges();
            return (true, "Thêm đồ ăn thành công");
        }

        public (bool Success, string Message) CapNhatDoAn(int id, string ten, decimal gia, string mota, int soluong)
        {
            if (string.IsNullOrWhiteSpace(ten))
                return (false, "Tên đồ ăn không được để trống!");

            if (gia < 0)
                return (false, "Giá đồ ăn không hợp lệ!");

            if (soluong < 0)
                return (false, "Số lượng không hợp lệ!");

            var repo = RequireRepo();
            var doAn = repo.GetById(id);
            if (doAn == null)
                return (false, "Không tìm thấy đồ ăn!");

            if (repo.ExistsByTenExcludingId(ten, id))
                return (false, "Tên đồ ăn đã tồn tại!");

            doAn.TenDoAn = ten;
            doAn.Gia = gia;
            doAn.MoTa = mota;
            doAn.SoLuong = soluong;
            doAn.TrangThai = soluong > 0 ? "Còn hàng" : "Hết hàng";

            repo.SaveChanges();
            return (true, "Cập nhật đồ ăn thành công");
        }

        public (bool Success, string Message) XoaDoAn(int id)
        {
            var repo = RequireRepo();
            var doAn = repo.GetById(id);
            if (doAn == null)
                return (false, "Không tìm thấy đồ ăn!");

            repo.Delete(doAn);
            repo.SaveChanges();
            return (true, "Xóa đồ ăn thành công");
        }

        public (bool Success, string Message) ThemDoAn(DataClasses1DataContext db, string ten, decimal gia, string mota, int soluong)
        {
            return new DoAnService(new DoAnRepository(db)).ThemDoAn(ten, gia, mota, soluong);
        }

        public (bool Success, string Message) CapNhatDoAn(DataClasses1DataContext db, int id, string ten, decimal gia, string mota, int soluong)
        {
            return new DoAnService(new DoAnRepository(db)).CapNhatDoAn(id, ten, gia, mota, soluong);
        }

        public (bool Success, string Message) XoaDoAn(DataClasses1DataContext db, int id)
        {
            return new DoAnService(new DoAnRepository(db)).XoaDoAn(id);
        }
    }
}
