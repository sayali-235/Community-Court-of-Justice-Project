using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.BrowseCase.Command.DeleteBrowseCase
{
    public record DeleteBrowseCaseCommand(int Id) : IRequest<bool>;
}
