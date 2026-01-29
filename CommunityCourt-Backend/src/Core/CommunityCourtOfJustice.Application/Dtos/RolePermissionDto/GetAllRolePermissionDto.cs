namespace CommunityCourtOfJustice.Application.Dtos.RolePermissionDto
{
    public class GetAllRolePermissionDto
    {
        public int RolePermissionId { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; } 
        public int? PermissionId { get; set; }
        public string? ModuleName { get; set; }
        public bool? IsView { get; set; }
        public bool? IsAdd { get; set; }
        public bool? IsUpdate { get; set; }
        public bool? IsDelete { get; set; }
        public string? UserName { get; set; }
    }
}
