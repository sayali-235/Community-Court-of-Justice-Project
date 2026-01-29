using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.PermissionsDto
{
    public class GetPermissionByRoleIdAndModuleNameDto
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
