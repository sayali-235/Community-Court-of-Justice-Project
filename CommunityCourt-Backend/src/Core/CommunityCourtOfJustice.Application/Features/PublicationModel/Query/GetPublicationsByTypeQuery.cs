using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.NewsAndUpdatesDto;
using CommunityCourtOfJustice.Application.Dtos.PublicationDto;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.PublicationModel.Query
{
    public record GetPublicationsByTypeQuery(string type) : IRequest<List<GetPublicationDto>>
    {
        public int? LanguageId { get; set; }

        public string? Title { get; set; }

        public string? SortBy { get; set; }
        public string? SortDirection { get; set; }


    };

}
