using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Application.Dtos.AdminUserDto
{
    public class GetAllAdminUserDto
    {
        public int AdminUserId { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public bool? IsOTPVerified { get; set; }

        public bool? IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public List<string> Roles { get; set; } = new List<string>();

    }
}
