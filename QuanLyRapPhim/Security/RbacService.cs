using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QuanLyRapPhim.Security
{
    public interface IRolePermissionProvider
    {
        IEnumerable<string> GetPermissionsForRole(string normalizedRole);
    }

    public interface IRbacService
    {
        bool HasPermission(string rawRole, string requiredPermission);
        bool CanAccessOwnResource(string currentUserId, string resourceOwnerId, string rawRole);
    }

    public class DefaultRolePermissionProvider : IRolePermissionProvider
    {
        private static readonly Dictionary<string, string[]> RolePermissionMap =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    RoleNames.Admin, new[]
                    {
                        Permissions.NhanVienView, Permissions.NhanVienManage, Permissions.NhanVienViewOwn,
                        Permissions.PhimView, Permissions.PhimManage,
                        Permissions.SuatChieuView, Permissions.SuatChieuManage,
                        Permissions.DoAnView, Permissions.DoAnManage,
                        Permissions.VeBook, Permissions.VeViewOwn
                    }
                },
                {
                    RoleNames.QuanLy, new[]
                    {
                        Permissions.NhanVienView, Permissions.NhanVienManage, Permissions.NhanVienViewOwn,
                        Permissions.PhimView, Permissions.PhimManage,
                        Permissions.SuatChieuView, Permissions.SuatChieuManage,
                        Permissions.DoAnView, Permissions.DoAnManage
                    }
                },
                {
                    RoleNames.NhanVien, new[]
                    {
                        Permissions.NhanVienViewOwn,
                        Permissions.PhimView,
                        Permissions.SuatChieuView,
                        Permissions.DoAnView
                    }
                },
                {
                    RoleNames.KhachHang, new[]
                    {
                        Permissions.PhimView,
                        Permissions.SuatChieuView,
                        Permissions.VeBook,
                        Permissions.VeViewOwn
                    }
                }
            };

        public IEnumerable<string> GetPermissionsForRole(string normalizedRole)
        {
            if (string.IsNullOrWhiteSpace(normalizedRole))
                return Enumerable.Empty<string>();

            string[] perms;
            return RolePermissionMap.TryGetValue(normalizedRole, out perms)
                ? perms
                : Enumerable.Empty<string>();
        }
    }

    public class RbacService : IRbacService
    {
        private readonly IRolePermissionProvider _provider;

        public RbacService() : this(new DefaultRolePermissionProvider()) { }

        public RbacService(IRolePermissionProvider provider)
        {
            if (provider == null) throw new ArgumentNullException("provider");
            _provider = provider;
        }

        public bool HasPermission(string rawRole, string requiredPermission)
        {
            if (string.IsNullOrWhiteSpace(rawRole) || string.IsNullOrWhiteSpace(requiredPermission))
                return false;

            var normalizedRole = RoleNames.Normalize(rawRole);
            var permissions = _provider.GetPermissionsForRole(normalizedRole);

            return permissions != null &&
                   permissions.Any(p => string.Equals(p, requiredPermission, StringComparison.OrdinalIgnoreCase));
        }

        public bool CanAccessOwnResource(string currentUserId, string resourceOwnerId, string rawRole)
        {
            if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(resourceOwnerId))
                return false;

            var normalizedRole = RoleNames.Normalize(rawRole);
            if (normalizedRole == RoleNames.Admin || normalizedRole == RoleNames.QuanLy)
                return true;

            return string.Equals(currentUserId.Trim(), resourceOwnerId.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}