using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsLetterLogs.Command
{
    public record DeleteLogCommand(int logId) : IRequest<bool>;

}
