using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Models;
using System;
using System.Linq;

namespace QuanLyRapPhim.Business.Repositories
{
    public class NhanVienRepository : INhanVienRepository
    {
        private readonly DataClasses1DataContext _db;

        public NhanVienRepository(DataClasses1DataContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public bool ExistsById(string idNV)
        {
            return _db.NhanViens.Any(o => o.ID_NV == idNV);
        }

        public bool ExistsBySdt(string sdt)
        {
            return _db.NhanViens.Any(o => o.SDT == sdt);
        }

        public bool ExistsBySdtExcludingId(string sdt, string excludeIdNV)
        {
            return _db.NhanViens.Any(o => o.SDT == sdt && o.ID_NV != excludeIdNV);
        }

        public NhanVien GetById(string idNV)
        {
            return _db.NhanViens.FirstOrDefault(o => o.ID_NV == idNV);
        }

        public void Add(NhanVien nv)
        {
            _db.NhanViens.InsertOnSubmit(nv);
        }

        public void Delete(NhanVien nv)
        {
            _db.NhanViens.DeleteOnSubmit(nv);
        }

        public void SaveChanges()
        {
            _db.SubmitChanges();
        }
    }
}
