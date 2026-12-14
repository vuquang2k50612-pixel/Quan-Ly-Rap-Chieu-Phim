using QuanLyRapPhim.Models;
using System.Collections.Generic;

namespace QuanLyRapPhim.Business.Interfaces
{
    public interface ISuatChieuRepository
    {
        int? GetThoiLuongPhim(int idPhim);
        List<SuatChieu> GetSuatChieuByPhong(int idPhong);
        SuatChieu GetById(int id);
        bool HasTickets(int idSuatChieu);
        void Add(SuatChieu suatChieu);
        void Delete(SuatChieu suatChieu);
        void SaveChanges();
    }
}
