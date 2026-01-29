using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.AboutUsDto;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CommunityCourtOfJustice.Application.Features.Header.Command.AddHeader {
    public record AddHeaderCommand(AddHeaderDto addHeaderDto) : IRequest<AddHeaderDto>;
    //public class AddHeaderCommand(AddHeaderDto addHeaderDto) : IRequest<AddHeaderDto> {
    //    public IFormFile Logo { get; set; } = null!;
    //    public int LanguageId {
    //        get; set;
    //    }
    //    public string CourtInfo { get; set; } = null!;
    //};
}
