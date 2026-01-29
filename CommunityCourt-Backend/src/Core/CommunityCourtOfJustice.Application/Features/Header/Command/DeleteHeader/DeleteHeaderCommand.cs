using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Header.Command.DeleteAboutUsContent {
    public record DeleteHeaderCommand(int headerId) : IRequest<bool>;
}
