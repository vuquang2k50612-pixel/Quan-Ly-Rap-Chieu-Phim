using Moq;
using QuanLyRapPhim.Business;
using QuanLyRapPhim.Business.Interfaces;
using QuanLyRapPhim.Models;
using System;
using System.Collections.Generic;
using Xunit;

namespace QuanLyRapPhim.Tests.Services
{
    public class SuatChieuServiceTests
    {
        [Fact]
        public void Constructor_RepositoryNull_NemArgumentNullException()
        {
            // Arrange & Act & Assert
            Assert.Throws<ArgumentNullException>(() => new SuatChieuService(null));
        }

        [Theory]
        [InlineData(18, 0, true)]   // Trùng hoàn toàn với suất 18:00 - 20:00
        [InlineData(19, 0, true)]   // Bắt đầu trong khi suất cũ đang chiếu
        [InlineData(17, 0, true)]   // Suất mới 17:00 - 19:00 lấn đầu suất cũ
        [InlineData(16, 0, false)]  // Biên dưới: kết thúc đúng 18:00 không trùng
        [InlineData(20, 0, false)]  // Biên trên: bắt đầu đúng 20:00 không trùng
        [InlineData(14, 0, false)]  // Cách xa trước đó
        public void KiemTraTrungGioChieu_CacKhungGioCungNgay_TraVeKetQuaDung(int gio, int phut, bool expectedTrung)
        {
            // Arrange
            var ngayChieu = new DateTime(2026, 5, 1, gio, phut, 0);
            var suatCu = new SuatChieu
            {
                ID_SuatChieu = 1,
                ID_Phim = 1,
                ID_Phong = 1,
                GioChieu = new DateTime(2026, 5, 1, 18, 0, 0)
            };

            var mockRepo = new Mock<ISuatChieuRepository>();
            mockRepo.Setup(r => r.GetThoiLuongPhim(1)).Returns(120);
            mockRepo.Setup(r => r.GetSuatChieuByPhong(1)).Returns(new List<SuatChieu> { suatCu });

            var service = new SuatChieuService(mockRepo.Object);

            // Act
            var isTrung = service.KiemTraTrungGioChieu(1, 1, ngayChieu);

            // Assert
            Assert.Equal(expectedTrung, isTrung);
        }

        [Fact]
        public void KiemTraTrungGioChieu_KhacNgayCungGio_TraVeFalse()
        {
            // Arrange
            var suatCu = new SuatChieu
            {
                ID_SuatChieu = 1,
                ID_Phim = 1,
                ID_Phong = 1,
                GioChieu = new DateTime(2026, 5, 1, 18, 0, 0)
            };

            var mockRepo = new Mock<ISuatChieuRepository>();
            mockRepo.Setup(r => r.GetThoiLuongPhim(1)).Returns(120);
            mockRepo.Setup(r => r.GetSuatChieuByPhong(1)).Returns(new List<SuatChieu> { suatCu });

            var service = new SuatChieuService(mockRepo.Object);

            // Act
            var isTrung = service.KiemTraTrungGioChieu(1, 1, new DateTime(2026, 5, 2, 18, 0, 0));

            // Assert
            Assert.False(isTrung);
        }

        [Fact]
        public void KiemTraTrungGioChieu_SuatQuaNuaDemChongLan_TraVeTrue()
        {
            // Arrange: suất cũ 23:00 ngày 01/05, thời lượng 120 phút -> kết thúc 01:00 ngày 02/05
            var suatCu = new SuatChieu
            {
                ID_SuatChieu = 1,
                ID_Phim = 1,
                ID_Phong = 1,
                GioChieu = new DateTime(2026, 5, 1, 23, 0, 0)
            };

            var mockRepo = new Mock<ISuatChieuRepository>();
            mockRepo.Setup(r => r.GetThoiLuongPhim(1)).Returns(120);
            mockRepo.Setup(r => r.GetSuatChieuByPhong(1)).Returns(new List<SuatChieu> { suatCu });

            var service = new SuatChieuService(mockRepo.Object);

            // Act: suất mới bắt đầu 00:30 ngày 02/05 -> trùng với suất cũ
            var isTrung = service.KiemTraTrungGioChieu(1, 1, new DateTime(2026, 5, 2, 0, 30, 0));

            // Assert
            Assert.True(isTrung);
        }

        [Fact]
        public void ThemSuatChieu_HopLeKhongTrungGio_ThemThanhCongVaLuuDB()
        {
            // Arrange
            var gioMoi = new DateTime(2026, 5, 1, 20, 30, 0);
            var mockRepo = new Mock<ISuatChieuRepository>();
            mockRepo.Setup(r => r.GetThoiLuongPhim(2)).Returns(110);
            mockRepo.Setup(r => r.GetSuatChieuByPhong(1)).Returns(new List<SuatChieu>());

            var service = new SuatChieuService(mockRepo.Object);

            // Act
            var result = service.ThemSuatChieu(2, 1, gioMoi, 80000m);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Thêm suất chiếu thành công!", result.Message);
            mockRepo.Verify(r => r.Add(It.Is<SuatChieu>(s =>
                s.ID_Phim == 2 && s.ID_Phong == 1 && s.GioChieu == gioMoi && s.Gia == 80000m)), Times.Once);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-60000)]
        public void ThemSuatChieu_GiaKhongDuong_TraVeFalseVaKhongGoiAdd(int gia)
        {
            // Arrange
            var mockRepo = new Mock<ISuatChieuRepository>();
            var service = new SuatChieuService(mockRepo.Object);

            // Act
            var result = service.ThemSuatChieu(1, 1, new DateTime(2026, 5, 1, 18, 0, 0), gia);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Giá vé phải lớn hơn 0!", result.Message);
            mockRepo.Verify(r => r.Add(It.IsAny<SuatChieu>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void ThemSuatChieu_TrungGioTrongCungPhong_TraVeFalseVaKhongGoiAdd()
        {
            // Arrange
            var suatCu = new SuatChieu
            {
                ID_SuatChieu = 1,
                ID_Phim = 1,
                ID_Phong = 1,
                GioChieu = new DateTime(2026, 5, 1, 18, 0, 0)
            };
            var mockRepo = new Mock<ISuatChieuRepository>();
            mockRepo.Setup(r => r.GetThoiLuongPhim(1)).Returns(120);
            mockRepo.Setup(r => r.GetSuatChieuByPhong(1)).Returns(new List<SuatChieu> { suatCu });

            var service = new SuatChieuService(mockRepo.Object);

            // Act
            var result = service.ThemSuatChieu(1, 1, new DateTime(2026, 5, 1, 19, 0, 0), 75000m);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Suất chiếu bị trùng giờ trong cùng phòng chiếu!", result.Message);
            mockRepo.Verify(r => r.Add(It.IsAny<SuatChieu>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void XoaSuatChieu_KhongTonTai_TraVeFalseVaKhongGoiDelete()
        {
            // Arrange
            var mockRepo = new Mock<ISuatChieuRepository>();
            mockRepo.Setup(r => r.GetById(It.IsAny<int>())).Returns((SuatChieu)null);
            var service = new SuatChieuService(mockRepo.Object);

            // Act
            var result = service.XoaSuatChieu(999);

            // Assert
            Assert.False(result.Success);
            mockRepo.Verify(r => r.Delete(It.IsAny<SuatChieu>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void XoaSuatChieu_DaCoKhachDatVe_TraVeFalseVaKhongGoiDelete()
        {
            // Arrange
            var sc = new SuatChieu { ID_SuatChieu = 10 };
            var mockRepo = new Mock<ISuatChieuRepository>();
            mockRepo.Setup(r => r.GetById(10)).Returns(sc);
            mockRepo.Setup(r => r.HasTickets(10)).Returns(true);

            var service = new SuatChieuService(mockRepo.Object);

            // Act
            var result = service.XoaSuatChieu(10);

            // Assert
            Assert.False(result.Success);
            Assert.Equal("Không thể xóa vì đã có khách đặt vé", result.Message);
            mockRepo.Verify(r => r.Delete(It.IsAny<SuatChieu>()), Times.Never);
            mockRepo.Verify(r => r.SaveChanges(), Times.Never);
        }

        [Fact]
        public void XoaSuatChieu_ChuaCoKhachDatVe_GoiDeleteVaSaveChangesDungMotLan()
        {
            // Arrange
            var sc = new SuatChieu { ID_SuatChieu = 11 };
            var mockRepo = new Mock<ISuatChieuRepository>();
            mockRepo.Setup(r => r.GetById(11)).Returns(sc);
            mockRepo.Setup(r => r.HasTickets(11)).Returns(false);

            var service = new SuatChieuService(mockRepo.Object);

            // Act
            var result = service.XoaSuatChieu(11);

            // Assert
            Assert.True(result.Success);
            Assert.Equal("Xóa suất chiếu thành công!", result.Message);
            mockRepo.Verify(r => r.Delete(sc), Times.Once);
            mockRepo.Verify(r => r.SaveChanges(), Times.Once);
        }
    }
}
