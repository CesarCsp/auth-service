namespace AuthService.Application.DTOs
{
    public class IdentityDataDto
    {
        public string AppCode { get; set; }
        public string AppName { get; set; }

        public string RoleCode { get; set; }
        public string RoleName { get; set; }

        public string? PermissionCode { get; set; }
        public string? PermissionName { get; set; }
    }
}
