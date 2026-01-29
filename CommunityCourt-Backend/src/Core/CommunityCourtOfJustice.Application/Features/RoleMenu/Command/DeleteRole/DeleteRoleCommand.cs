using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Command.DeleteRole
{
    public record DeleteRoleCommand(int roleId):IRequest<bool>;
    
}
