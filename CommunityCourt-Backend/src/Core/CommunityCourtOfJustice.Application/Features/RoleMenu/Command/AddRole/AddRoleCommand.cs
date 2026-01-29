using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Command.AddRole
{
    public record AddRoleCommand(AddRoleDto addroleDto):IRequest<AddRoleDto>;
    
}
