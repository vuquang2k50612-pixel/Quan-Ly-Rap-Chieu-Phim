using QuanLyRapPhim.Models;

namespace QuanLyRapPhim.Business.Interfaces
{
    public interface IDoAnRepository
    {
        bool ExistsByTen(string tenDoAn);
        bool ExistsByTenExcludingId(string tenDoAn, int excludeId);
        QuanLyDoAn GetById(int id);
        void Add(QuanLyDoAn doAn);
        void Delete(QuanLyDoAn doAn);
        void SaveChanges();
    }
}
