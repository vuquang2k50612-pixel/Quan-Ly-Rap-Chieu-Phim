using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyRapPhim.Business.Repositories
{
    public class SuatChieuRepository : ISuatChieuRepository
    {
        private readonly DataClasses1DataContext _db;

        public SuatChieuRepository(DataClasses1DataContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public int? GetThoiLuongPhim(int idPhim)
        {
            return _db.QLDanh_Sach_Phims
                .Where(p => p.ID_Phim == idPhim)
                .Select(p => p.ThoiLuong)
                .FirstOrDefault();
        }

        public List<SuatChieu> GetSuatChieuByPhong(int idPhong)
        {
            return _db.SuatChieus
                .Where(s => s.ID_Phong == idPhong && s.GioChieu.HasValue)
                .ToList();
        }

        public SuatChieu GetById(int id)
        {
            return _db.SuatChieus.FirstOrDefault(s => s.ID_SuatChieu == id);
        }

        public bool HasTickets(int idSuatChieu)
        {
            return _db.Ves.Any(v => v.ID_SuatChieu == idSuatChieu);
        }

        public void Add(SuatChieu suatChieu)
        {
            _db.SuatChieus.InsertOnSubmit(suatChieu);
        }

        public void Delete(SuatChieu suatChieu)
        {
            _db.SuatChieus.DeleteOnSubmit(suatChieu);
        }

        public void SaveChanges()
        {
            _db.SubmitChanges();
        }
    }
}
