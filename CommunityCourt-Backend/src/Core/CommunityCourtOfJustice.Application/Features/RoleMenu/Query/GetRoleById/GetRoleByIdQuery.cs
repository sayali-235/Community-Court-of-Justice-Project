using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.RoleDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.RoleMenu.Query.GetRoleById
{
    public record GetRoleByIdQuery(int roleId):IRequest<GetRoleDto>;
}
