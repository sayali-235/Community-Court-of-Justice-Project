using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Command.UpdateRole
{
    public record UpdateRoleCommand(int roleId,UpdateRoleDto updateRoleDto):IRequest<UpdateRoleDto>;
     
}
