using QuanLyRapPhim.Models;

namespace QuanLyRapPhim.Business.Interfaces
{
    public interface INhanVienService
    {
        (bool Success, string Message) ThemNhanVien(NhanVien nv);
        (bool Success, string Message) CapNhatNhanVien(NhanVien nvMoi);
        (bool Success, string Message) XoaNhanVien(string id);

        (bool Success, string Message) ThemNhanVien(DataClasses1DataContext db, NhanVien nv);
        (bool Success, string Message) CapNhatNhanVien(DataClasses1DataContext db, NhanVien nvMoi);
        (bool Success, string Message) XoaNhanVien(DataClasses1DataContext db, string id);
    }
}
