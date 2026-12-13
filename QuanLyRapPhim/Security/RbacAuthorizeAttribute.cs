using System;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace QuanLyRapPhim.Security
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RbacAuthorizeAttribute : AuthorizeAttribute
    {
        private readonly IRbacService _rbacService;

        public string Permission { get; set; }

        public RbacAuthorizeAttribute() : this(new RbacService())
        {
        }

        public RbacAuthorizeAttribute(string permission) : this(new RbacService())
        {
            Permission = permission;
        }

        public RbacAuthorizeAttribute(IRbacService rbacService)
        {
            _rbacService = rbacService ?? new RbacService();
        }
        // Ham kiem tra quyen truy cap
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext == null || httpContext.Session == null)
                return false;
            // Kiem tra dang nhap
            var currentRole = ResolveCurrentRole(httpContext);
            if (string.IsNullOrWhiteSpace(currentRole))
                return false;

            if (string.IsNullOrWhiteSpace(Permission))
                return true;

            return _rbacService.HasPermission(currentRole, Permission);
        }
        // Ham xu ly khi khong co quyen truy cap     
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            var httpContext = filterContext.HttpContext;
            var currentRole = ResolveCurrentRole(httpContext);
            bool isAuthenticated = !string.IsNullOrWhiteSpace(currentRole); // Kiem tra da dang nhap chua

            if (IsApiOrAjaxRequest(httpContext.Request))
            {
                httpContext.Response.StatusCode = isAuthenticated
                    ? (int)HttpStatusCode.Forbidden // 403 neu da dang nhap
                    : (int)HttpStatusCode.Unauthorized; // 401 neu chua dang nhap
                httpContext.Response.TrySkipIisCustomErrors = true;

                filterContext.Result = new JsonResult
                {
                    Data = new
                    {
                        success = false,
                        status = httpContext.Response.StatusCode,
                        message = isAuthenticated
                            ? "403 Forbidden: Ban khong co quyen thuc hien thao tac nay (" + Permission + ")."
                            : "401 Unauthorized: Vui long dang nhap de tiep tuc."
                    },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                return;
            }
            // Khi da dang nhung khong co quyen 
            if (isAuthenticated)
            {
                filterContext.Result = new HttpStatusCodeResult(
                    HttpStatusCode.Forbidden,
                    "Ban khong co quyen truy cap chuc nang nay.");
                return;
            }
            // Khi chua dang nhap
            bool isCustomerPage = Permission == Permissions.VeViewOwn || Permission == Permissions.VeBook;

            filterContext.Result = new RedirectToRouteResult(
            new RouteValueDictionary(new
            {
                controller = isCustomerPage ? "DNKH" : "DangNhapNhanVien",
                action = isCustomerPage ? "DNKH" : "DangNhapNhanVien"
            }));
        }
        // Ham kiem tra role 
        private static string ResolveCurrentRole(HttpContextBase httpContext)
        {
            if (httpContext.Session["Role"] != null)
                return httpContext.Session["Role"].ToString();

            if (httpContext.Session["ID_TK"] != null)
                return RoleNames.KhachHang;

            var headerRole = httpContext.Request.Headers["X-Role"];
            if (!string.IsNullOrWhiteSpace(headerRole))
                return headerRole;

            return string.Empty;
        }
        // Ham kiem tra co phai la api hay ajax     
        private static bool IsApiOrAjaxRequest(HttpRequestBase request)
        {
            if (request == null)
                return false;

            if (request.IsAjaxRequest())
                return true;

            var accept = request.Headers["Accept"] ?? string.Empty;
            if (accept.IndexOf("application/json", StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            var path = request.Path ?? string.Empty;
            return path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase);
        }
    }
}