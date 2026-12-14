using Moq;
using QuanLyRapPhim.Business;
using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Models;
using QuanLyRapPhim.ViewModels;
using System;
using System.Collections.Generic;
using Xunit;

namespace QuanLyRapPhim.Tests.Services
{
    public class DatVeServiceTests
    {
        [Fact]
        public void Constructor_RepositoryNull_NemArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new DatVeService(null));
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void XacNhanThanhToan_ChuaChonGhe_TraVeFalseVaKhongLuuDB(string gheChon)
        {
            // Arrange
            var mockRepo = new Mock<IDatVeRepository>();
            var service = new DatVeService(mockRepo.Object);

            // Act
            var result = service.XacNhanThanhToan(1, gheChon, "", 0, null, "0", 1);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Vui lòng chọn ít nhất một ghế!", result.Message);
            mockRepo.Verify(r => r.AddVe(It.IsAny<Ve>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void XacNhanThanhToan_SuatChieuKhongTonTai_TraVeFalseVaKhongLuuDB()
        {
            // Arrange
            var mockRepo = new Mock<IDatVeRepository>();
            mockRepo.Setup(r => r.GetSuatChieuById(99)).Returns((SuatChieu)null);
            var service = new DatVeService(mockRepo.Object);

            // Act
            var result = service.XacNhanThanhToan(99, "A1", "", 0, null, "60000", 1);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Không tìm thấy suất chiếu!", result.Message);
            mockRepo.Verify(r => r.AddVe(It.IsAny<Ve>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void XacNhanThanhToan_DatNhieuGheKhongDoAn_ThemDungSoVeVaLuuDB()
        {
            // Arrange
            var mockRepo = new Mock<IDatVeRepository>();
            mockRepo.Setup(r => r.GetSuatChieuById(5)).Returns(new SuatChieu { ID_SuatChieu = 5, ID_Phong = 2 });
            mockRepo.Setup(r => r.GetGheId("A1", 2)).Returns(101);
            mockRepo.Setup(r => r.GetGheId("A2", 2)).Returns(102);
            mockRepo.Setup(r => r.HasTicketForSeat(5, It.IsAny<int>())).Returns(false);

            var addedTickets = new List<Ve>();
            mockRepo.Setup(r => r.AddVe(It.IsAny<Ve>())).Callback<Ve>(v => addedTickets.Add(v));

            var service = new DatVeService(mockRepo.Object);

            // Act
            var result = service.XacNhanThanhToan(5, "A1, A2", "", 0, null, "120000", 7);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Thanh toán thành công!", result.Message);
            Assert.Equal(2, addedTickets.Count);
            Assert.Equal("A1", addedTickets[0].So_Ghe);
            Assert.Equal("A2", addedTickets[1].So_Ghe);
            Assert.All(addedTickets, v => Assert.Equal(2, v.TrangThai));
            mockRepo.Verify(r => r.AddVe(It.IsAny<Ve>()), Times.Exactly(2));
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void XacNhanThanhToan_CoGheDaBan_ChiThemVeChoGheConTrong()
        {
            // Arrange
            var mockRepo = new Mock<IDatVeRepository>();
            mockRepo.Setup(r => r.GetSuatChieuById(5)).Returns(new SuatChieu { ID_SuatChieu = 5, ID_Phong = 1 });
            mockRepo.Setup(r => r.GetGheId("A1", 1)).Returns(10);
            mockRepo.Setup(r => r.GetGheId("A2", 1)).Returns(11);
            mockRepo.Setup(r => r.HasTicketForSeat(5, 10)).Returns(true);   // A1 đã bán
            mockRepo.Setup(r => r.HasTicketForSeat(5, 11)).Returns(false);  // A2 còn trống

            var service = new DatVeService(mockRepo.Object);

            // Act
            var result = service.XacNhanThanhToan(5, "A1, A2", "", 0, null, "120000", 3);

            // Assert
            Assert.True(result.Success);
            mockRepo.Verify(r => r.AddVe(It.Is<Ve>(v => v.ID_Ghe == 11 && v.So_Ghe == "A2")), Times.Once);
            mockRepo.Verify(r => r.AddVe(It.Is<Ve>(v => v.ID_Ghe == 10)), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void XacNhanThanhToan_MuaDoAnDuTonKho_TruSoLuongVaGiuTrangThaiConHang()
        {
            // Arrange
            var combo = new QuanLyDoAn { ID = 1, TenDoAn = "Combo 1", SoLuong = 10, TrangThai = "Còn hàng" };
            var mockRepo = new Mock<IDatVeRepository>();
            mockRepo.Setup(r => r.GetSuatChieuById(5)).Returns(new SuatChieu { ID_SuatChieu = 5, ID_Phong = 1 });
            mockRepo.Setup(r => r.GetGheId("B1", 1)).Returns(20);
            mockRepo.Setup(r => r.HasTicketForSeat(5, 20)).Returns(false);
            mockRepo.Setup(r => r.GetDoAnById(1)).Returns(combo);

            var doAnList = new List<DoAnItem>
            {
                new DoAnItem { id = 1, tenDoAn = "Combo 1", soLuong = 3 }
            };

            var service = new DatVeService(mockRepo.Object);

            // Act
            var result = service.XacNhanThanhToan(5, "B1", "Combo 1", 3, doAnList, "210000", 4);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(7, combo.SoLuong);
            Assert.Equal("Còn hàng", combo.TrangThai);
            mockRepo.Verify(r => r.AddVe(It.IsAny<Ve>()), Times.Once);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void XacNhanThanhToan_MuaHetTonKhoDoAn_ChuyenTrangThaiHetHang()
        {
            // Arrange
            var combo = new QuanLyDoAn { ID = 2, TenDoAn = "Bắp Phô Mai", SoLuong = 2, TrangThai = "Còn hàng" };
            var mockRepo = new Mock<IDatVeRepository>();
            mockRepo.Setup(r => r.GetSuatChieuById(5)).Returns(new SuatChieu { ID_SuatChieu = 5, ID_Phong = 1 });
            mockRepo.Setup(r => r.GetGheId("B2", 1)).Returns(21);
            mockRepo.Setup(r => r.HasTicketForSeat(5, 21)).Returns(false);
            mockRepo.Setup(r => r.GetDoAnById(2)).Returns(combo);

            var doAnList = new List<DoAnItem>
            {
                new DoAnItem { id = 2, tenDoAn = "Bắp Phô Mai", soLuong = 2 }
            };

            var service = new DatVeService(mockRepo.Object);

            // Act
            var result = service.XacNhanThanhToan(5, "B2", "Bắp Phô Mai", 2, doAnList, "150000", 4);

            // Assert
            Assert.True(result.Success);
            Assert.Equal(0, combo.SoLuong);
            Assert.Equal("Hết hàng", combo.TrangThai);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Fact]
        public void XacNhanThanhToan_DoAnKhongDuSoLuong_TraVeFalseVaKhongLuuDB()
        {
            // Arrange
            var combo = new QuanLyDoAn { ID = 3, TenDoAn = "Combo Đôi", SoLuong = 1, TrangThai = "Còn hàng" };
            var mockRepo = new Mock<IDatVeRepository>();
            mockRepo.Setup(r => r.GetSuatChieuById(5)).Returns(new SuatChieu { ID_SuatChieu = 5, ID_Phong = 1 });
            mockRepo.Setup(r => r.GetDoAnById(3)).Returns(combo);

            var doAnList = new List<DoAnItem>
            {
                new DoAnItem { id = 3, tenDoAn = "Combo Đôi", soLuong = 5 }
            };

            var service = new DatVeService(mockRepo.Object);

            // Act
            var result = service.XacNhanThanhToan(5, "C1, C2", "Combo Đôi", 5, doAnList, "500000", 4);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Món ăn không đủ số lượng!", result.Message);
            Assert.Equal(1, combo.SoLuong);
            mockRepo.Verify(r => r.AddVe(It.IsAny<Ve>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void XacNhanThanhToan_GheKhongTonTaiTrongPhong_TraVeFalseVaKhongLuuDB()
        {
            // Arrange
            var mockRepo = new Mock<IDatVeRepository>();
            mockRepo.Setup(r => r.GetSuatChieuById(5)).Returns(new SuatChieu { ID_SuatChieu = 5, ID_Phong = 1 });
            mockRepo.Setup(r => r.GetGheId("Z99", 1)).Returns(0);

            var service = new DatVeService(mockRepo.Object);

            // Act
            var result = service.XacNhanThanhToan(5, "Z99", "", 0, null, "60000", 4);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Ghế Z99 không tồn tại trong phòng chiếu!", result.Message);
            mockRepo.Verify(r => r.AddVe(It.IsAny<Ve>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }
    }
}
