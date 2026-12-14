using QuanLyRapPhim.Models;

namespace QuanLyRapPhim.Business.Interfaces
{
    public interface INhanVienRepository
    {
        bool ExistsById(string idNV);
        bool ExistsBySdt(string sdt);
        bool ExistsBySdtExcludingId(string sdt, string excludeIdNV);
        NhanVien GetById(string idNV);
        void Add(NhanVien nv);
        void Delete(NhanVien nv);
        void SaveChanges();
    }
}
