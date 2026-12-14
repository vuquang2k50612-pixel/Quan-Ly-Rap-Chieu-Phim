using QuanLyRapPhim.Models;

namespace QuanLyRapPhim.Business.Interfaces
{
    public interface IDoAnService
    {
        (bool Success, string Message) ThemDoAn(string ten, decimal gia, string mota, int soluong);
        (bool Success, string Message) CapNhatDoAn(int id, string ten, decimal gia, string mota, int soluong);
        (bool Success, string Message) XoaDoAn(int id);

        (bool Success, string Message) ThemDoAn(DataClasses1DataContext db, string ten, decimal gia, string mota, int soluong);
        (bool Success, string Message) CapNhatDoAn(DataClasses1DataContext db, int id, string ten, decimal gia, string mota, int soluong);
        (bool Success, string Message) XoaDoAn(DataClasses1DataContext db, int id);
    }
}
