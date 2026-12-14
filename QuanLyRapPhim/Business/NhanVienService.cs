using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Business.Repositories;
using QuanLyRapPhim.Models;
using System;

namespace QuanLyRapPhim.Business
{
    public class NhanVienService : INhanVienService
    {
        private readonly INhanVienRepository _repo;

        public NhanVienService()
        {
        }

        public NhanVienService(INhanVienRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        private INhanVienRepository RequireRepo()
        {
            if (_repo == null)
                throw new InvalidOperationException("Chưa khởi tạo INhanVienRepository cho NhanVienService.");
            return _repo;
        }

        public (bool Success, string Message) ThemNhanVien(NhanVien nv)
        {
            if (nv == null)
                throw new ArgumentNullException(nameof(nv));

            var repo = RequireRepo();

            if (repo.ExistsById(nv.ID_NV))
                return (false, "Mã nhân viên đã tồn tại!");

            if (repo.ExistsBySdt(nv.SDT))
                return (false, "Số điện thoại đã tồn tại!");

            repo.Add(nv);
            repo.SaveChanges();
            return (true, "Thêm nhân viên thành công");
        }

        public (bool Success, string Message) CapNhatNhanVien(NhanVien nvMoi)
        {
            if (nvMoi == null)
                throw new ArgumentNullException(nameof(nvMoi));

            var repo = RequireRepo();
            var nv = repo.GetById(nvMoi.ID_NV);
            if (nv == null)
                return (false, "Không tìm thấy nhân viên!");

            if (repo.ExistsBySdtExcludingId(nvMoi.SDT, nvMoi.ID_NV))
                return (false, "Số điện thoại đã tồn tại!");

            nv.TenNV = nvMoi.TenNV;
            nv.NgaySinh = nvMoi.NgaySinh;
            nv.PasswordHash = nvMoi.PasswordHash;
            nv.ThoiGianTuyen = nvMoi.ThoiGianTuyen;
            nv.GioiTinh = nvMoi.GioiTinh;
            nv.Email = nvMoi.Email;
            nv.VaiTro = nvMoi.VaiTro;
            nv.SDT = nvMoi.SDT;
            nv.Luong = nvMoi.Luong;

            repo.SaveChanges();
            return (true, "Cập nhật thông tin nhân viên thành công");
        }

        public (bool Success, string Message) XoaNhanVien(string id)
        {
            var repo = RequireRepo();
            var nv = repo.GetById(id);
            if (nv == null)
                return (false, "Không tìm thấy nhân viên!");

            repo.Delete(nv);
            repo.SaveChanges();
            return (true, "Xóa nhân viên thành công");
        }

        public (bool Success, string Message) ThemNhanVien(DataClasses1DataContext db, NhanVien nv)
        {
            return new NhanVienService(new NhanVienRepository(db)).ThemNhanVien(nv);
        }

        public (bool Success, string Message) CapNhatNhanVien(DataClasses1DataContext db, NhanVien nvMoi)
        {
            return new NhanVienService(new NhanVienRepository(db)).CapNhatNhanVien(nvMoi);
        }

        public (bool Success, string Message) XoaNhanVien(DataClasses1DataContext db, string id)
        {
            return new NhanVienService(new NhanVienRepository(db)).XoaNhanVien(id);
        }
    }
}
