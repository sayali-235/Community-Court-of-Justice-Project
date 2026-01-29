using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.AdminUserDto
{
    public class CreateAdminUserDto
    {
        public string UserName { get; set; } = null!;
        [EmailAddress]
        public string Email { get; set; } = null!;

        public string Password { get; set; } = null!;

        public bool? IsActive { get; set; } = true;
        public int RoleId { get; set; }

        public List<int> RoleIds { get; set; } = new List<int>();
    }
}
