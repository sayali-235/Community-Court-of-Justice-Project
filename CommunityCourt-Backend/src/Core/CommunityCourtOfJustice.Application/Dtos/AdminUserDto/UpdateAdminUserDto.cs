using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.AdminUserDto
{
    public class UpdateAdminUserDto
    {
        public int AdminUserId { get; set; }

        public string UserName { get; set; } = null!;
        [EmailAddress]
        public string Email { get; set; } = null!;

        public string? Password { get; set; }  

        public bool? IsActive { get; set; }

        public List<int> RoleIds { get; set; } = new List<int>();
    }
}
