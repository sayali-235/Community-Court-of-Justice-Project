using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.AdminUserDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.AdminUser.Query.GetAdminUserById
{
    public record GetAdminUserByIdQuery(int Id) : IRequest<GetAdminUserByIdDto>;
}
