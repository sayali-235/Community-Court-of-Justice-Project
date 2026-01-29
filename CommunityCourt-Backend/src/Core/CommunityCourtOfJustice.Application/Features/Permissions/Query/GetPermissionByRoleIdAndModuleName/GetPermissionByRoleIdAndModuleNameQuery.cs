using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.PermissionsDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Permissions.Query.GetPermissionByRoleIdAndModuleName
{
    public record GetPermissionByRoleIdAndModuleNameQuery(string moduleName):IRequest<GetPermissionByRoleIdAndModuleNameDto>;
     
}
