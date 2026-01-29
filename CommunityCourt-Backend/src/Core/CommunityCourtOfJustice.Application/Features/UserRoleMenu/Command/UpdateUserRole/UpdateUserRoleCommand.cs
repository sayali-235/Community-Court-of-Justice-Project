using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.UserRoleDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.UserRoleMenu.Command.UpdateUserRole
{
    public record UpdateUserRoleCommand(int userRoleId,UpdateUserRoleDto updateUserRoleDto):IRequest<UpdateUserRoleDto>;
    
}
