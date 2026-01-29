using System;
using System.Collections.Generic;

namespace CommunityCourtOfJustice.Domain.Entities
{

    public partial class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public int CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? DeletedBy { get; set; }
        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<Permission> permissions { get; set; }=new List<Permission>();
        public virtual AdminUser CreatedByNavigation { get; set; } = null!;  
        public virtual AdminUser? UpdatedByNavigation { get; set; }
        public virtual AdminUser? DeletedByNavigation { get; set; }

    }
} 