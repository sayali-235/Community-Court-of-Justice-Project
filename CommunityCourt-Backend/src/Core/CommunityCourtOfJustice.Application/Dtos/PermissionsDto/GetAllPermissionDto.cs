namespace CommunityCourtOfJustice.Application.Dtos.PermissionsDto
{
    public class GetAllPermissionDto
    {
        public int PermissionId { get; set; }
        public string ModuleName { get; set; }
        public int? RoleId { get; set; }
        public bool IsView { get; set; }
        public bool IsAdd { get; set; }
        public bool IsUpdate { get; set; }
        public bool IsDelete { get; set; }
    }
}
