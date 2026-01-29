using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.RoleDto
{
    public class UpdateRoleDto
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = null!;
    }
}
