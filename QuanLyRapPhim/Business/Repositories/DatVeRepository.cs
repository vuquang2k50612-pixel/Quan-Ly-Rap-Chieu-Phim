using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Models;
using System;
using System.Linq;

namespace QuanLyRapPhim.Business.Repositories
{
    public class DatVeRepository : IDatVeRepository
    {
        private readonly DataClasses1DataContext _db;

        public DatVeRepository(DataClasses1DataContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public SuatChieu GetSuatChieuById(int idSuatChieu)
        {
            return _db.SuatChieus.FirstOrDefault(s => s.ID_SuatChieu == idSuatChieu);
        }

        public int GetGheId(string soGhe, int idPhong)
        {
            return _db.Ghes
                .Where(g => g.So_Ghe == soGhe && g.ID_Phong == idPhong)
                .Select(g => g.ID_Ghe)
                .FirstOrDefault();
        }

        public bool HasTicketForSeat(int idSuatChieu, int idGhe)
        {
            return _db.Ves.Any(v => v.ID_SuatChieu == idSuatChieu && v.ID_Ghe == idGhe);
        }

        public void AddVe(Ve ve)
        {
            _db.Ves.InsertOnSubmit(ve);
        }

        public QuanLyDoAn GetDoAnById(int idDoAn)
        {
            return _db.QuanLyDoAns.FirstOrDefault(d => d.ID == idDoAn);
        }

        public void SaveChanges()
        {
            _db.SubmitChanges();
        }
    }
}
