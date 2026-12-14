using QuanLyRapPhim.Models;

namespace QuanLyRapPhim.Business.Interfaces
{
    public interface IDatVeRepository
    {
        SuatChieu GetSuatChieuById(int idSuatChieu);
        int GetGheId(string soGhe, int idPhong);
        bool HasTicketForSeat(int idSuatChieu, int idGhe);
        void AddVe(Ve ve);
        QuanLyDoAn GetDoAnById(int idDoAn);
        void SaveChanges();
    }
}
