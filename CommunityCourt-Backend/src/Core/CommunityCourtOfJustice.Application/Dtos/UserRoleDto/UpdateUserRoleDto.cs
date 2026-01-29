using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.UserRoleDto
{
    public class UpdateUserRoleDto
    {
        public int UserRoleId { get; set; }
        public int RoleId { get; set; }
        public int AdminUserId { get; set; }
    }
}
