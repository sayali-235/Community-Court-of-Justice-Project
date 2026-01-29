using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetAllMultimediaUnique;
using CommunityCourtOfJustice.Application.Features.Multimedia.Query.GetMultimedia;
using CommunityCourtOfJustice.Application.Features.PublicationModel.Query;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class MultimediaRepository : IMultimediaRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public MultimediaRepository(ApplicationDbContext applicationDbContext, ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;
            _loggedInUserService = loggedInUserService;
        }

        public async Task<Multimedium> AddMultimediaAsync(Multimedium multimedium)
        {
            multimedium.CreatedBy = int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.Multimedia.AddAsync(multimedium);
            await _applicationDbContext.SaveChangesAsync();
            return multimedium; 
        }

        public async Task<Publication> AddPublicationAsync(Publication publication)
        {
            publication.CreatedBy = int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.Publications.AddAsync(publication);
            await _applicationDbContext.SaveChangesAsync();
            return publication;
        }

        public async Task<bool> DeleteMultimediumAsync(Multimedium multimedium)
        {
            var duplicateEntries = await _applicationDbContext.Multimedia
                .Where(c =>
                    c.Id != multimedium.Id &&
                    c.Title == multimedium.Title &&
                    c.LanguageId == multimedium.LanguageId &&
                    c.IsDeleted == false)
                .ToListAsync();

            // 3. Soft delete all duplicates
            foreach (var duplicate in duplicateEntries)
            {

                duplicate.IsDeleted = true;
                duplicate.DeletedBy = int.Parse(_loggedInUserService.UserId);
                duplicate.DeletedAt = DateTime.UtcNow;
            }
            multimedium.DeletedAt = DateTime.UtcNow;
            multimedium.DeletedBy = int.Parse(_loggedInUserService.UserId);
            multimedium.IsDeleted = true;

            _applicationDbContext.Multimedia.Update(multimedium);
            _applicationDbContext.Multimedia.UpdateRange(duplicateEntries);
            return await _applicationDbContext.SaveChangesAsync() > 0;
            // multimedium.IsDeleted = true;
            //_applicationDbContext.Multimedia.Update(multimedium);
            //await  _applicationDbContext.SaveChangesAsync();
            // return true; 
        }

        //public async Task<IEnumerable<Multimedium>> GetAllMultimediaAsync()
        //{
        //    return await _applicationDbContext.Multimedia.Where(c => c.IsDeleted == false).OrderByDescending(c=>c.EventDate).ToListAsync();
        //}

        public async Task<IEnumerable<Multimedium>> GetAllMultimediaAsync(GetMultimediaQuery request)
        {
            var baseQuery = _applicationDbContext.Multimedia
                .Include(x => x.Language) 
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.EventDate)
            .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<Multimedium, GetMultimediaQuery>(baseQuery, request);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<Multimedium>> GetAllMultimediaUniqueAsync(GetAllMultimediaUniqueQuery request)
        {
            var baseQuery = _applicationDbContext.Multimedia
                .Include(x => x.Language)
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.EventDate)
                .AsQueryable();

            var dataFromDb = await baseQuery.ToListAsync();

            var uniqueByTitleAndLanguage = dataFromDb
                .GroupBy(m => new { m.Title, m.LanguageId })
                .Select(g => g.OrderByDescending(m => m.EventDate).First())
                .AsQueryable();

            var filteredUniqueResults = DynamicSearchHelper
                .ApplyDynamicFilters<Multimedium, GetAllMultimediaUniqueQuery>(
                    uniqueByTitleAndLanguage, request);

            return filteredUniqueResults;
        }







        public async Task<Multimedium> GetMultimediumByIdAsync(int multimediumId)
        {
            var content =await _applicationDbContext.Multimedia.FindAsync(multimediumId);
            return content; 
        }

        public async Task<Publication> GetPublicationByIdAsync(int publicationId)
        {
            return await _applicationDbContext.Publications.Where(v => v.IsDeleted == false && v.Id == publicationId).FirstOrDefaultAsync();
        }

        //return await _applicationDbContext.Publications
            //                .Where(n => !n.IsDeleted && n.Type == type)
            //                .ToListAsync();

        public async Task<IEnumerable<Publication>> GetPublicationsByTypeAsync(string type, GetPublicationsByTypeQuery request)
        {
            

            var baseQuery = _applicationDbContext.Publications
                .Include(x=>x.Language)
                            .Where(n => !n.IsDeleted && n.Type == type)
                            .AsQueryable();

            var query = DynamicSearchHelper.ApplyDynamicFilters<Publication, GetPublicationsByTypeQuery>(baseQuery, request);

            return await query.ToListAsync();
        }

        public async Task<Multimedium> UpdateMultimediumAsync(Multimedium multimedium)
        {
            multimedium.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.Multimedia.Update(multimedium);
            await _applicationDbContext.SaveChangesAsync();
            return multimedium;
        }

        public async Task<Publication> UpdatePublicationAsync(Publication publication)
        {
                publication.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.Publications.Update(publication);
            await _applicationDbContext.SaveChangesAsync();
            return publication;
        }

        public async Task<bool> DeletePublicationAsync(Publication publication)
        {
            publication.IsDeleted = true;
            _applicationDbContext.Publications.Update(publication);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }
        public async Task<IEnumerable<string>> GetDistinctTypes()
        {
            return await _applicationDbContext.Publications
                .Select(n => n.Type)
                .Distinct()
                .ToListAsync();
        }


        //public async Task<IEnumerable<Publication>> GetAllPublications(string? searchText,string? type)
        //{
        //    return await _applicationDbContext.Publications
        //        .Where(n => !n.IsDeleted &&
        //            (string.IsNullOrEmpty(searchText) ||
        //             n.Title.Contains(searchText) || n.Type == type))
        //        .ToListAsync();
        //}

        public async Task<IEnumerable<Publication>> GetAllPublications(string? searchText, string? type)
        {
            return await _applicationDbContext.Publications
                .Where(n => !n.IsDeleted &&
                    (string.IsNullOrEmpty(searchText) || n.Title.Contains(searchText)) &&
                    (string.IsNullOrEmpty(type) || n.Type == type))
                .ToListAsync();
        }





    }
}
