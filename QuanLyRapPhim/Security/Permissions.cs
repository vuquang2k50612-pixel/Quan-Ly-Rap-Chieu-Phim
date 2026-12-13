using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyRapPhim.Security
{
    public static class RoleNames
    {
        public const string Admin = "Admin";
        public const string QuanLy = "QuanLy";
        public const string NhanVien = "NhanVien";
        public const string KhachHang = "KhachHang";

        // Chuan hoa ten Role tu DB cu (ho tro ca tieng Viet co dau)
        public static string Normalize(string rawRole)
        {
            if (string.IsNullOrWhiteSpace(rawRole))
                return string.Empty;

            var trimmed = rawRole.Trim();

            if (trimmed.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Quản trị", StringComparison.OrdinalIgnoreCase))
                return Admin;

            if (trimmed.Equals("QuanLy", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Quản lý", StringComparison.OrdinalIgnoreCase))
                return QuanLy;

            if (trimmed.Equals("NhanVien", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Nhân viên", StringComparison.OrdinalIgnoreCase))
                return NhanVien;

            if (trimmed.Equals("KhachHang", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Khách hàng", StringComparison.OrdinalIgnoreCase))
                return KhachHang;

            return trimmed;
        }
    }
    // Dinh nghia cac danh sach hang so quyen 
    public static class Permissions
    {
        public const string NhanVienView = "nhanvien.view";
        public const string NhanVienManage = "nhanvien.manage";
        public const string NhanVienViewOwn = "nhanvien.view_own";

        public const string PhimView = "phim.view";
        public const string PhimManage = "phim.manage";

        public const string SuatChieuView = "suatchieu.view";
        public const string SuatChieuManage = "suatchieu.manage";

        public const string DoAnView = "doan.view";
        public const string DoAnManage = "doan.manage";

        public const string VeBook = "ve.book";
        public const string VeViewOwn = "ve.view_own";
    }
}