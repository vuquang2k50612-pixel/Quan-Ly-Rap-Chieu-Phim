using QuanLyRapPhim.Models;
using QuanLyRapPhim.ViewModels;
using System.Collections.Generic;

namespace QuanLyRapPhim.Business.Interfaces
{
    public interface IDatVeService
    {
        (bool Success, string Message) XacNhanThanhToan(
            int id,
            string gheChon,
            string tenDoAn,
            int soLuong,
            List<DoAnItem> doAnList,
            string tongTien,
            int idTK);

        (bool Success, string Message) XacNhanThanhToan(
            DataClasses1DataContext db,
            int id,
            string gheChon,
            string tenDoAn,
            int soLuong,
            List<DoAnItem> doAnList,
            string tongTien,
            int idTK);
    }
}
