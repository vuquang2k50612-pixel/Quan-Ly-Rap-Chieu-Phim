using Moq;
using QuanLyRapPhim.Security;
using System.Collections.Specialized;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Xunit;

namespace QuanLyRapPhim.Tests.Security
{
    public class RbacAuthorizeAttributeTests
    {
        private class TestableRbacAuthorizeAttribute : RbacAuthorizeAttribute
        {
            public TestableRbacAuthorizeAttribute(IRbacService rbacService, string permission)
                : base(rbacService)
            {
                Permission = permission;
            }

            public bool CallAuthorizeCore(HttpContextBase httpContext)
            {
                return AuthorizeCore(httpContext);
            }

            public void CallHandleUnauthorizedRequest(AuthorizationContext filterContext)
            {
                HandleUnauthorizedRequest(filterContext);
            }
        }

        private static Mock<HttpContextBase> TaoMockHttpContext(
            string sessionRole = null,
            int? sessionIdTK = null,
            string headerRole = null,
            bool isAjax = false,
            string path = "/QLNV/DSNV",
            string acceptHeader = null)
        {
            var headers = new NameValueCollection();
            if (!string.IsNullOrEmpty(headerRole))
                headers["X-Role"] = headerRole;
            if (isAjax)
                headers["X-Requested-With"] = "XMLHttpRequest";
            if (!string.IsNullOrEmpty(acceptHeader))
                headers["Accept"] = acceptHeader;

            var mockSession = new Mock<HttpSessionStateBase>();
            mockSession.Setup(s => s["Role"]).Returns(sessionRole);
            mockSession.Setup(s => s["ID_TK"]).Returns(sessionIdTK.HasValue ? (object)sessionIdTK.Value : null);

            var mockRequest = new Mock<HttpRequestBase>();
            mockRequest.Setup(r => r.Headers).Returns(headers);
            mockRequest.Setup(r => r["X-Requested-With"]).Returns(isAjax ? "XMLHttpRequest" : null);
            mockRequest.Setup(r => r.Path).Returns(path);

            var mockResponse = new Mock<HttpResponseBase>();
            mockResponse.SetupProperty(r => r.StatusCode, 200);
            mockResponse.SetupProperty(r => r.TrySkipIisCustomErrors, false);

            var mockContext = new Mock<HttpContextBase>();
            mockContext.Setup(c => c.Session).Returns(mockSession.Object);
            mockContext.Setup(c => c.Request).Returns(mockRequest.Object);
            mockContext.Setup(c => c.Response).Returns(mockResponse.Object);

            return mockContext;
        }

        [Fact]
        public void AuthorizeCore_HttpContextNull_TraVeFalseVaKhongGoiRbacService()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            var allowed = attr.CallAuthorizeCore(null);

            // Assert
            Assert.False(allowed);
            mockRbac.Verify(s => s.HasPermission(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void AuthorizeCore_ChuaDangNhap_TraVeFalseVaKhongGoiRbacService()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = TaoMockHttpContext(sessionRole: null, sessionIdTK: null);
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            var allowed = attr.CallAuthorizeCore(mockContext.Object);

            // Assert
            Assert.False(allowed);
            mockRbac.Verify(s => s.HasPermission(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void AuthorizeCore_CoDuQuyen_TraVeTrueVaGoiHasPermissionDungMotLan()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            mockRbac.Setup(s => s.HasPermission("Quản lý", Permissions.NhanVienManage)).Returns(true);

            var mockContext = TaoMockHttpContext(sessionRole: "Quản lý");
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            var allowed = attr.CallAuthorizeCore(mockContext.Object);

            // Assert
            Assert.True(allowed);
            mockRbac.Verify(s => s.HasPermission("Quản lý", Permissions.NhanVienManage), Times.Once);
        }

        [Fact]
        public void AuthorizeCore_KhachHangDangNhapBangIdTK_TuDongGanRoleKhachHang()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            mockRbac.Setup(s => s.HasPermission(RoleNames.KhachHang, Permissions.VeViewOwn)).Returns(true);

            var mockContext = TaoMockHttpContext(sessionRole: null, sessionIdTK: 12);
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.VeViewOwn);

            // Act
            var allowed = attr.CallAuthorizeCore(mockContext.Object);

            // Assert
            Assert.True(allowed);
            mockRbac.Verify(s => s.HasPermission(RoleNames.KhachHang, Permissions.VeViewOwn), Times.Once);
        }

        [Fact]
        public void HandleUnauthorizedRequest_ChuaDangNhapGoiAjax_TraVe401UnauthorizedJson()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = TaoMockHttpContext(sessionRole: null, isAjax: true);
            var filterContext = new AuthorizationContext { HttpContext = mockContext.Object };
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            attr.CallHandleUnauthorizedRequest(filterContext);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, mockContext.Object.Response.StatusCode);
            Assert.IsType<JsonResult>(filterContext.Result);
        }

        [Fact]
        public void HandleUnauthorizedRequest_DaDangNhapNhungThieuQuyenGoiAjax_TraVe403ForbiddenJson()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = TaoMockHttpContext(sessionRole: "Nhân viên", isAjax: true);
            var filterContext = new AuthorizationContext { HttpContext = mockContext.Object };
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            attr.CallHandleUnauthorizedRequest(filterContext);

            // Assert
            Assert.Equal((int)HttpStatusCode.Forbidden, mockContext.Object.Response.StatusCode);
            Assert.IsType<JsonResult>(filterContext.Result);
        }

        [Fact]
        public void HandleUnauthorizedRequest_DaDangNhapThieuQuyenTrangWeb_TraVe403HttpStatusCodeResult()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = TaoMockHttpContext(sessionRole: "Nhân viên", isAjax: false);
            var filterContext = new AuthorizationContext { HttpContext = mockContext.Object };
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            attr.CallHandleUnauthorizedRequest(filterContext);

            // Assert
            var statusResult = Assert.IsType<HttpStatusCodeResult>(filterContext.Result);
            Assert.Equal((int)HttpStatusCode.Forbidden, statusResult.StatusCode);
        }

        [Theory]
        [InlineData(Permissions.VeViewOwn, "DNKH", "DNKH")]
        [InlineData(Permissions.VeBook, "DNKH", "DNKH")]
        [InlineData(Permissions.NhanVienManage, "DangNhapNhanVien", "DangNhapNhanVien")]
        [InlineData(Permissions.PhimManage, "DangNhapNhanVien", "DangNhapNhanVien")]
        public void HandleUnauthorizedRequest_ChuaDangNhapTrangWeb_ChuyenHuongDungTrangDangNhap(
            string permission,
            string expectedController,
            string expectedAction)
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = TaoMockHttpContext(sessionRole: null, isAjax: false);
            var filterContext = new AuthorizationContext { HttpContext = mockContext.Object };
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, permission);

            // Act
            attr.CallHandleUnauthorizedRequest(filterContext);

            // Assert
            var redirectResult = Assert.IsType<RedirectToRouteResult>(filterContext.Result);
            Assert.Equal(expectedController, redirectResult.RouteValues["controller"]);
            Assert.Equal(expectedAction, redirectResult.RouteValues["action"]);
        }

        [Fact]
        public void AuthorizeCore_SessionNull_TraVeFalseVaKhongGoiRbacService()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = new Mock<HttpContextBase>();
            mockContext.Setup(c => c.Session).Returns((HttpSessionStateBase)null);
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            var allowed = attr.CallAuthorizeCore(mockContext.Object);

            // Assert
            Assert.False(allowed);
            mockRbac.Verify(s => s.HasPermission(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void AuthorizeCore_ChiGuiHeaderXRoleGiaMao_KhongChoPhepTruyCap()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = TaoMockHttpContext(sessionRole: null, sessionIdTK: null, headerRole: RoleNames.Admin);
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            var allowed = attr.CallAuthorizeCore(mockContext.Object);

            // Assert
            Assert.False(allowed);
            mockRbac.Verify(s => s.HasPermission(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void AuthorizeCore_DaDangNhapVaKhongYeuCauPermission_TraVeTrue()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = TaoMockHttpContext(sessionRole: "Nhân viên");
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, null);

            // Act
            var allowed = attr.CallAuthorizeCore(mockContext.Object);

            // Assert
            Assert.True(allowed);
            mockRbac.Verify(s => s.HasPermission(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void HandleUnauthorizedRequest_RequestAcceptJsonChuaDangNhap_TraVe401Json()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = TaoMockHttpContext(sessionRole: null, isAjax: false, acceptHeader: "application/json");
            var filterContext = new AuthorizationContext { HttpContext = mockContext.Object };
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            attr.CallHandleUnauthorizedRequest(filterContext);

            // Assert
            Assert.Equal((int)HttpStatusCode.Unauthorized, mockContext.Object.Response.StatusCode);
            Assert.IsType<JsonResult>(filterContext.Result);
        }

        [Fact]
        public void HandleUnauthorizedRequest_RequestDuongDanApiThieuQuyen_TraVe403Json()
        {
            // Arrange
            var mockRbac = new Mock<IRbacService>();
            var mockContext = TaoMockHttpContext(sessionRole: "Nhân viên", isAjax: false, path: "/api/nhanvien");
            var filterContext = new AuthorizationContext { HttpContext = mockContext.Object };
            var attr = new TestableRbacAuthorizeAttribute(mockRbac.Object, Permissions.NhanVienManage);

            // Act
            attr.CallHandleUnauthorizedRequest(filterContext);

            // Assert
            Assert.Equal((int)HttpStatusCode.Forbidden, mockContext.Object.Response.StatusCode);
            Assert.IsType<JsonResult>(filterContext.Result);
        }
    }
}
