using Moq;
using QuanLyRapPhim.Business;
using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Models;
using System;
using Xunit;

namespace QuanLyRapPhim.Tests.Services
{
    public class DoAnServiceTests
    {
        [Fact]
        public void Constructor_RepositoryNull_NemArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new DoAnService(null));
        }

        [Fact]
        public void ThemDoAn_DuLieuHopLeVaConHang_TraVeTrueVaLuuDB()
        {
            // Arrange
            var mockRepo = new Mock<IDoAnRepository>();
            mockRepo.Setup(r => r.ExistsByTen("Combo Bắp Nước")).Returns(false);

            QuanLyDoAn addedItem = null;
            mockRepo.Setup(r => r.Add(It.IsAny<QuanLyDoAn>()))
                .Callback<QuanLyDoAn>(d => addedItem = d);

            var service = new DoAnService(mockRepo.Object);

            // Act
            var result = service.ThemDoAn("Combo Bắp Nước", 85000m, "1 bắp lớn + 2 nước", 20);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Thêm đồ ăn thành công", result.Message);
            Assert.NotNull(addedItem);
            Assert.Equal("Còn hàng", addedItem.TrangThai);
            Assert.Equal(20, addedItem.SoLuong);
            mockRepo.Verify(r => r.Add(It.IsAny<QuanLyDoAn>()), Times.Once);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Theory]
        [InlineData(0, "Hết hàng")]
        [InlineData(1, "Còn hàng")]
        [InlineData(50, "Còn hàng")]
        public void ThemDoAn_NhieuMucSoLuong_GanDungTrangThaiTonKho(int soLuong, string expectedTrangThai)
        {
            // Arrange
            var mockRepo = new Mock<IDoAnRepository>();
            mockRepo.Setup(r => r.ExistsByTen(It.IsAny<string>())).Returns(false);

            QuanLyDoAn addedItem = null;
            mockRepo.Setup(r => r.Add(It.IsAny<QuanLyDoAn>()))
                .Callback<QuanLyDoAn>(d => addedItem = d);

            var service = new DoAnService(mockRepo.Object);

            // Act
            var result = service.ThemDoAn("Bắp Rang Bơ", 45000m, "Bắp ngọt", soLuong);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(addedItem);
            Assert.Equal(expectedTrangThai, addedItem.TrangThai);
            mockRepo.Verify(r => r.Add(It.IsAny<QuanLyDoAn>()), Times.Once);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void ThemDoAn_TenDaTonTai_TraVeFalseVaKhongGoiAdd()
        {
            // Arrange
            var mockRepo = new Mock<IDoAnRepository>();
            mockRepo.Setup(r => r.ExistsByTen("Coca Cola")).Returns(true);
            var service = new DoAnService(mockRepo.Object);

            // Act
            var result = service.ThemDoAn("Coca Cola", 30000m, "Ly lớn", 15);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Đồ ăn đã tồn tại!", result.Message);
            mockRepo.Verify(r => r.Add(It.IsAny<QuanLyDoAn>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Theory]
        [InlineData("", 50000, 10)]
        [InlineData("   ", 50000, 10)]
        [InlineData(null, 50000, 10)]
        [InlineData("Combo 1", -1000, 10)]
        [InlineData("Combo 1", 50000, -1)]
        public void ThemDoAn_DuLieuKhongHopLe_TraVeFalseVaKhongLuuDB(string ten, int gia, int soLuong)
        {
            // Arrange
            var mockRepo = new Mock<IDoAnRepository>();
            var service = new DoAnService(mockRepo.Object);

            // Act
            var result = service.ThemDoAn(ten, gia, "Mô tả", soLuong);

            // Assert
            Assert.False(result.Success);
            mockRepo.Verify(r => r.Add(It.IsAny<QuanLyDoAn>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void CapNhatDoAn_IdTonTai_CapNhatThongTinVaLuuDB()
        {
            // Arrange
            var existing = new QuanLyDoAn
            {
                ID = 1,
                TenDoAn = "Combo Cũ",
                Gia = 50000m,
                MoTa = "Mô tả cũ",
                SoLuong = 5,
                TrangThai = "Còn hàng"
            };
            var mockRepo = new Mock<IDoAnRepository>();
            mockRepo.Setup(r => r.GetById(1)).Returns(existing);
            var service = new DoAnService(mockRepo.Object);

            // Act
            var result = service.CapNhatDoAn(1, "Combo Mới", 75000m, "Mô tả mới", 0);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Cập nhật đồ ăn thành công", result.Message);
            Assert.Equal("Combo Mới", existing.TenDoAn);
            Assert.Equal(75000m, existing.Gia);
            Assert.Equal(0, existing.SoLuong);
            Assert.Equal("Hết hàng", existing.TrangThai);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void CapNhatDoAn_IdKhongTonTai_TraVeFalseVaKhongLuuDB()
        {
            // Arrange
            var mockRepo = new Mock<IDoAnRepository>();
            mockRepo.Setup(r => r.GetById(It.IsAny<int>())).Returns((QuanLyDoAn)null);
            var service = new DoAnService(mockRepo.Object);

            // Act
            var result = service.CapNhatDoAn(999, "Combo Mới", 75000m, "Mô tả", 10);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Không tìm thấy đồ ăn!", result.Message);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void CapNhatDoAn_TenTrungMonKhac_TraVeFalseVaKhongLuuDB()
        {
            // Arrange
            var existing = new QuanLyDoAn { ID = 1, TenDoAn = "Combo Cũ", Gia = 50000m, SoLuong = 5 };
            var mockRepo = new Mock<IDoAnRepository>();
            mockRepo.Setup(r => r.GetById(1)).Returns(existing);
            mockRepo.Setup(r => r.ExistsByTenExcludingId("Coca Cola", 1)).Returns(true);
            var service = new DoAnService(mockRepo.Object);

            // Act
            var result = service.CapNhatDoAn(1, "Coca Cola", 30000m, "Mô tả", 10);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Tên đồ ăn đã tồn tại!", result.Message);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void XoaDoAn_IdTonTai_GoiDeleteVaSaveChangesDungMotLan()
        {
            // Arrange
            var existing = new QuanLyDoAn { ID = 2, TenDoAn = "Pepsi" };
            var mockRepo = new Mock<IDoAnRepository>();
            mockRepo.Setup(r => r.GetById(2)).Returns(existing);
            var service = new DoAnService(mockRepo.Object);

            // Act
            var result = service.XoaDoAn(2);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Xóa đồ ăn thành công", result.Message);
            mockRepo.Verify(r => r.Delete(existing), Times.Once);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void XoaDoAn_IdKhongTonTai_TraVeFalseVaKhongGoiDelete()
        {
            // Arrange
            var mockRepo = new Mock<IDoAnRepository>();
            mockRepo.Setup(r => r.GetById(It.IsAny<int>())).Returns((QuanLyDoAn)null);
            var service = new DoAnService(mockRepo.Object);

            // Act
            var result = service.XoaDoAn(404);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Không tìm thấy đồ ăn!", result.Message);
            mockRepo.Verify(r => r.Delete(It.IsAny<QuanLyDoAn>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }
    }
}
