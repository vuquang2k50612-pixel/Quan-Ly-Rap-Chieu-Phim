using QuanLyRapPhim.Models;
using System;

namespace QuanLyRapPhim.Business.Interfaces
{
    public interface ISuatChieuService
    {
        bool KiemTraTrungGioChieu(int idPhim, int idPhong, DateTime gioChieu);
        (bool Success, string Message) ThemSuatChieu(int idPhim, int idPhong, DateTime gioChieu, decimal gia);
        (bool Success, string Message) XoaSuatChieu(int id);

        bool KiemTraTrungGioChieu(DataClasses1DataContext db, int idPhim, int idPhong, DateTime gioChieu);
        (bool Success, string Message) ThemSuatChieu(DataClasses1DataContext db, int idPhim, int idPhong, DateTime gioChieu, decimal gia);
        (bool Success, string Message) XoaSuatChieu(DataClasses1DataContext db, int id);
    }
}
