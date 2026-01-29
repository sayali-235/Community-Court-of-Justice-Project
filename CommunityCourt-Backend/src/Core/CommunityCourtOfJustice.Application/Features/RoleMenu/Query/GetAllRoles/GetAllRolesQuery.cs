using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetAllRoles
{
    public record GetAllRolesQuery:IRequest<IEnumerable<GetRoleDto>>
    { 
        public string ?RoleName { get; set; } = null!;
    }
}
