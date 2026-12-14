using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Models;
using System;
using System.Linq;

namespace QuanLyRapPhim.Business.Repositories
{
    public class DoAnRepository : IDoAnRepository
    {
        private readonly DataClasses1DataContext _db;

        public DoAnRepository(DataClasses1DataContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        public bool ExistsByTen(string tenDoAn)
        {
            return _db.QuanLyDoAns.Any(o => o.TenDoAn == tenDoAn);
        }

        public bool ExistsByTenExcludingId(string tenDoAn, int excludeId)
        {
            return _db.QuanLyDoAns.Any(o => o.TenDoAn == tenDoAn && o.ID != excludeId);
        }

        public QuanLyDoAn GetById(int id)
        {
            return _db.QuanLyDoAns.FirstOrDefault(o => o.ID == id);
        }

        public void Add(QuanLyDoAn doAn)
        {
            _db.QuanLyDoAns.InsertOnSubmit(doAn);
        }

        public void Delete(QuanLyDoAn doAn)
        {
            _db.QuanLyDoAns.DeleteOnSubmit(doAn);
        }

        public void SaveChanges()
        {
            _db.SubmitChanges();
        }
    }
}
