using Moq;
using QuanLyRapPhim.Business;
using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Models;
using System;
using Xunit;

namespace QuanLyRapPhim.Tests.Services
{
    public class NhanVienServiceTests
    {
        private static NhanVien TaoNhanVienMau(string id = "NV01", string sdt = "0912345678")
        {
            return new NhanVien
            {
                ID_NV = id,
                TenNV = "Nguyễn Văn A",
                PasswordHash = "MatKhau123",
                NgaySinh = new DateTime(2000, 1, 15),
                GioiTinh = "Nam",
                SDT = sdt,
                Email = "nva@gmail.com",
                VaiTro = "Nhân viên",
                Luong = 8000000m,
                ThoiGianTuyen = new DateTime(2025, 3, 1)
            };
        }

        [Fact]
        public void Constructor_RepositoryNull_NemArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new NhanVienService(null));
        }

        [Fact]
        public void ThemNhanVien_NhanVienNull_NemArgumentNullException()
        {
            // Arrange
            var mockRepo = new Mock<INhanVienRepository>();
            var service = new NhanVienService(mockRepo.Object);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => service.ThemNhanVien(null));
            mockRepo.Verify(r => r.Add(It.IsAny<NhanVien>()), Times.Never);
        }

        [Fact]
        public void ThemNhanVien_DuLieuHopLe_ThemThanhCongVaLuuDB()
        {
            // Arrange
            var nv = TaoNhanVienMau("NV01", "0912345678");
            var mockRepo = new Mock<INhanVienRepository>();
            mockRepo.Setup(r => r.ExistsById("NV01")).Returns(false);
            mockRepo.Setup(r => r.ExistsBySdt("0912345678")).Returns(false);

            var service = new NhanVienService(mockRepo.Object);

            // Act
            var result = service.ThemNhanVien(nv);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Thêm nhân viên thành công", result.Message);
            mockRepo.Verify(r => r.Add(nv), Times.Once);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void ThemNhanVien_MaNhanVienDaTonTai_TraVeFalseVaKhongGoiAdd()
        {
            // Arrange
            var nv = TaoNhanVienMau("NV01", "0912345678");
            var mockRepo = new Mock<INhanVienRepository>();
            mockRepo.Setup(r => r.ExistsById("NV01")).Returns(true);

            var service = new NhanVienService(mockRepo.Object);

            // Act
            var result = service.ThemNhanVien(nv);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Mã nhân viên đã tồn tại!", result.Message);
            mockRepo.Verify(r => r.Add(It.IsAny<NhanVien>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void ThemNhanVien_SoDienThoaiDaTonTai_TraVeFalseVaKhongGoiAdd()
        {
            // Arrange
            var nv = TaoNhanVienMau("NV02", "0912345678");
            var mockRepo = new Mock<INhanVienRepository>();
            mockRepo.Setup(r => r.ExistsById("NV02")).Returns(false);
            mockRepo.Setup(r => r.ExistsBySdt("0912345678")).Returns(true);

            var service = new NhanVienService(mockRepo.Object);

            // Act
            var result = service.ThemNhanVien(nv);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Số điện thoại đã tồn tại!", result.Message);
            mockRepo.Verify(r => r.Add(It.IsAny<NhanVien>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void CapNhatNhanVien_HopLe_CapNhatThongTinVaLuuDB()
        {
            // Arrange
            var existing = TaoNhanVienMau("NV01", "0912345678");
            var nvMoi = TaoNhanVienMau("NV01", "0988888888");
            nvMoi.TenNV = "Trần Thị B";
            nvMoi.VaiTro = "Quản lý";
            nvMoi.Luong = 15000000m;

            var mockRepo = new Mock<INhanVienRepository>();
            mockRepo.Setup(r => r.GetById("NV01")).Returns(existing);
            mockRepo.Setup(r => r.ExistsBySdtExcludingId("0988888888", "NV01")).Returns(false);

            var service = new NhanVienService(mockRepo.Object);

            // Act
            var result = service.CapNhatNhanVien(nvMoi);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Cập nhật thông tin nhân viên thành công", result.Message);
            Assert.Equal("Trần Thị B", existing.TenNV);
            Assert.Equal("Quản lý", existing.VaiTro);
            Assert.Equal("0988888888", existing.SDT);
            Assert.Equal(15000000m, existing.Luong);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void CapNhatNhanVien_IdKhongTonTai_TraVeFalseVaKhongLuuDB()
        {
            // Arrange
            var nvMoi = TaoNhanVienMau("NV99", "0988888888");
            var mockRepo = new Mock<INhanVienRepository>();
            mockRepo.Setup(r => r.GetById("NV99")).Returns((NhanVien)null);

            var service = new NhanVienService(mockRepo.Object);

            // Act
            var result = service.CapNhatNhanVien(nvMoi);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Không tìm thấy nhân viên!", result.Message);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void CapNhatNhanVien_SdtTrungNhanVienKhac_TraVeFalseVaKhongLuuDB()
        {
            // Arrange
            var existing = TaoNhanVienMau("NV01", "0912345678");
            var nvMoi = TaoNhanVienMau("NV01", "0900000000");

            var mockRepo = new Mock<INhanVienRepository>();
            mockRepo.Setup(r => r.GetById("NV01")).Returns(existing);
            mockRepo.Setup(r => r.ExistsBySdtExcludingId("0900000000", "NV01")).Returns(true);

            var service = new NhanVienService(mockRepo.Object);

            // Act
            var result = service.CapNhatNhanVien(nvMoi);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Số điện thoại đã tồn tại!", result.Message);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void XoaNhanVien_IdTonTai_GoiDeleteVaSaveChangesDungMotLan()
        {
            // Arrange
            var existing = TaoNhanVienMau("NV01");
            var mockRepo = new Mock<INhanVienRepository>();
            mockRepo.Setup(r => r.GetById("NV01")).Returns(existing);

            var service = new NhanVienService(mockRepo.Object);

            // Act
            var result = service.XoaNhanVien("NV01");

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Xóa nhân viên thành công", result.Message);
            mockRepo.Verify(r => r.Delete(existing), Times.Once);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void XoaNhanVien_IdKhongTonTai_TraVeFalseVaKhongGoiDelete()
        {
            // Arrange
            var mockRepo = new Mock<INhanVienRepository>();
            mockRepo.Setup(r => r.GetById(It.IsAny<string>())).Returns((NhanVien)null);

            var service = new NhanVienService(mockRepo.Object);

            // Act
            var result = service.XoaNhanVien("NV404");

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Không tìm thấy nhân viên!", result.Message);
            mockRepo.Verify(r => r.Delete(It.IsAny<NhanVien>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }
    }
}
