using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.MessageCenterDto;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.MessageCenter.Query.GetMessages
{
    public record GetMessagesQuery : IRequest<IEnumerable<MessageCenterDto>>
    {
        public string? Name { get; set; } 
        public string? Email { get; set; }
        public bool? IsActive { get; set; }

        public string? Status { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }





    };

}
