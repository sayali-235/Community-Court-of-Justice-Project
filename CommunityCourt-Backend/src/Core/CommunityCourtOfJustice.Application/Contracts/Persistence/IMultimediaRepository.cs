using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.PublicationDto;
using CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetAllMultimediaUnique;
using CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetMultimedia;
using CommunityCourtOfJustice.Application.Features.NewsLetter.Query;
using CommunityCourtOfJustice.Application.Features.PublicationModel.Query;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IMultimediaRepository
    {
         Task<IEnumerable<Multimedium>>GetAllMultimediaAsync(GetMultimediaQuery request);
        Task<IEnumerable<Multimedium>> GetAllMultimediaUniqueAsync(GetAllMultimediaUniqueQuery request);
        Task<Multimedium> AddMultimediaAsync(Multimedium multimedium);
        Task<Multimedium> UpdateMultimediumAsync(Multimedium multimedium);
        Task<Multimedium> GetMultimediumByIdAsync(int multimediumId);
        Task<bool> DeleteMultimediumAsync(Multimedium multimedium);
        Task<IEnumerable<Publication>> GetPublicationsByTypeAsync(string type, GetPublicationsByTypeQuery request);
        Task<Publication> AddPublicationAsync(Publication publication);
        Task<Publication> UpdatePublicationAsync(Publication publication);
        Task<Publication> GetPublicationByIdAsync(int publicationId);
        Task<bool> DeletePublicationAsync(Publication publication);

        Task<IEnumerable<string>> GetDistinctTypes();
        Task<IEnumerable<Publication>> GetAllPublications(string? searchText, string? type);




    }
}
