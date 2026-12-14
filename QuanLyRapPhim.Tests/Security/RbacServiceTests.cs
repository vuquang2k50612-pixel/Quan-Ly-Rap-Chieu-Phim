using Moq;
using QuanLyRapPhim.Security;
using System;
using Xunit;

namespace QuanLyRapPhim.Tests.Security
{
    public class RbacServiceTests
    {
        [Fact]
        public void Constructor_ProviderNull_NemArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new RbacService(null));
        }

        [Theory]
        [InlineData("Admin", RoleNames.Admin)]
        [InlineData("  admin ", RoleNames.Admin)]
        [InlineData("Quản trị", RoleNames.Admin)]
        [InlineData("QuanLy", RoleNames.QuanLy)]
        [InlineData("Quản lý", RoleNames.QuanLy)]
        [InlineData("NhanVien", RoleNames.NhanVien)]
        [InlineData("Nhân viên", RoleNames.NhanVien)]
        [InlineData("KhachHang", RoleNames.KhachHang)]
        [InlineData("Khách hàng", RoleNames.KhachHang)]
        [InlineData("", "")]
        [InlineData("   ", "")]
        [InlineData(null, "")]
        [InlineData("Khac", "Khac")]
        public void Normalize_NhieuDinhDangRole_TraVeTenChuan(string rawRole, string expected)
        {
            // Arrange & Act
            var actual = RoleNames.Normalize(rawRole);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        // Admin: toàn quyền
        [InlineData("Admin", Permissions.NhanVienManage, true)]
        [InlineData("Quản trị", Permissions.PhimManage, true)]
        [InlineData("Admin", Permissions.VeBook, true)]
        // Quản lý: quản trị nghiệp vụ rạp, không có quyền đặt vé khách
        [InlineData("Quản lý", Permissions.NhanVienManage, true)]
        [InlineData("Quản lý", Permissions.DoAnManage, true)]
        [InlineData("QuanLy", Permissions.SuatChieuManage, true)]
        [InlineData("Quản lý", Permissions.VeBook, false)]
        // Nhân viên: Least Privilege - chỉ được xem và xem hồ sơ cá nhân, không được quản trị
        [InlineData("Nhân viên", Permissions.NhanVienViewOwn, true)]
        [InlineData("Nhân viên", Permissions.PhimView, true)]
        [InlineData("Nhân viên", Permissions.NhanVienManage, false)]
        [InlineData("Nhân viên", Permissions.DoAnManage, false)]
        [InlineData("Nhân viên", Permissions.PhimManage, false)]
        // Khách hàng: chỉ xem lịch chiếu, đặt vé và xem vé của mình
        [InlineData("Khách hàng", Permissions.VeBook, true)]
        [InlineData("Khách hàng", Permissions.VeViewOwn, true)]
        [InlineData("KhachHang", Permissions.NhanVienView, false)]
        [InlineData("KhachHang", Permissions.SuatChieuManage, false)]
        // Vai trò không tồn tại
        [InlineData("Guest", Permissions.PhimView, false)]
        public void HasPermission_VoiDefaultProvider_TuanThuNguyenTacLeastPrivilege(
            string rawRole,
            string permission,
            bool expected)
        {
            // Arrange
            var service = new RbacService();

            // Act
            var actual = service.HasPermission(rawRole, permission);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("", Permissions.PhimView)]
        [InlineData("   ", Permissions.PhimView)]
        [InlineData(null, Permissions.PhimView)]
        [InlineData("Admin", "")]
        [InlineData("Admin", "   ")]
        [InlineData("Admin", null)]
        public void HasPermission_RoleHoacPermissionRong_TraVeFalseVaKhongGoiProvider(
            string rawRole,
            string permission)
        {
            // Arrange
            var mockProvider = new Mock<IRolePermissionProvider>();
            var service = new RbacService(mockProvider.Object);

            // Act
            var actual = service.HasPermission(rawRole, permission);

            // Assert
            Assert.False(actual);
            mockProvider.Verify(p => p.GetPermissionsForRole(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void HasPermission_DungMockProvider_ChuanHoaRoleVaKhongPhanBietHoaThuong()
        {
            // Arrange
            var mockProvider = new Mock<IRolePermissionProvider>();
            mockProvider.Setup(p => p.GetPermissionsForRole(RoleNames.NhanVien))
                .Returns(new[] { Permissions.PhimView, Permissions.DoAnView });

            var service = new RbacService(mockProvider.Object);

            // Act
            var allowed = service.HasPermission("Nhân viên", "PHIM.VIEW");
            var denied = service.HasPermission("Nhân viên", Permissions.NhanVienManage);

            // Assert
            Assert.True(allowed);
            Assert.False(denied);
            mockProvider.Verify(p => p.GetPermissionsForRole(RoleNames.NhanVien), Times.Exactly(2));
        }

        [Fact]
        public void HasPermission_ProviderTraVeNull_TraVeFalse()
        {
            // Arrange
            var mockProvider = new Mock<IRolePermissionProvider>();
            mockProvider.Setup(p => p.GetPermissionsForRole(It.IsAny<string>()))
                .Returns((string[])null);

            var service = new RbacService(mockProvider.Object);

            // Act
            var actual = service.HasPermission("Admin", Permissions.PhimManage);

            // Assert
            Assert.False(actual);
            mockProvider.Verify(p => p.GetPermissionsForRole(RoleNames.Admin), Times.Once);
        }

        [Theory]
        // Chính chủ được phép truy cập
        [InlineData("NV01", "NV01", "Nhân viên", true)]
        [InlineData("nv01", " NV01 ", "NhanVien", true)]
        [InlineData("10", "10", "Khách hàng", true)]
        // Không phải chính chủ -> chặn (Row-level Security)
        [InlineData("NV01", "NV02", "Nhân viên", false)]
        [InlineData("10", "11", "Khách hàng", false)]
        // Admin và Quản lý có quyền xem tài nguyên của người khác
        [InlineData("AD01", "NV02", "Admin", true)]
        [InlineData("QL01", "11", "Quản lý", true)]
        // Thiếu thông tin định danh -> chặn
        [InlineData("", "10", "Admin", false)]
        [InlineData("10", "", "Admin", false)]
        [InlineData(null, "10", "Khách hàng", false)]
        [InlineData("10", null, "Khách hàng", false)]
        public void CanAccessOwnResource_RowLevelSecurity_TraVeKetQuaDung(
            string currentUserId,
            string resourceOwnerId,
            string rawRole,
            bool expected)
        {
            // Arrange
            var service = new RbacService();

            // Act
            var actual = service.CanAccessOwnResource(currentUserId, resourceOwnerId, rawRole);

            // Assert
            Assert.Equal(expected, actual);
        }
    }
}
