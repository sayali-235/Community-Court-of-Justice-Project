using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Contracts.Identity;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Application.Features.CauseOrganograms.Query.GetContentByTypeofPage;
using CommunityCourtOfJustice.Application.Features.Judges.Query.GetAllJudgeByJudgeType;
using CommunityCourtOfJustice.Domain.Entities;
using CommunityCourtOfJustice.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace CommunityCourtOfJustice.Persistence.Repositories
{
    public class JudgeRepository : IJudgeRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;
        private readonly ILoggedInUserService _loggedInUserService;
        public JudgeRepository(ApplicationDbContext applicationDbContext,ILoggedInUserService loggedInUserService)
        {
            _applicationDbContext = applicationDbContext;   
            _loggedInUserService = loggedInUserService;
        }
        public async Task<Judge> AddJudgeAsync(Judge judge)
        { 
            judge.CreatedAt = DateTime.Now;
            judge.CreatedBy=int.Parse(_loggedInUserService.UserId);
            await _applicationDbContext.Judges.AddAsync(judge);
            await _applicationDbContext.SaveChangesAsync();
            return judge;
        }

        public async Task<bool> DeletedJudgeAsync(Judge judge)
        { 
            judge.DeletedAt= DateTime.Now;
            judge.DeletedBy = int.Parse(_loggedInUserService.UserId) ;
            judge.IsDeleted = true;
            _applicationDbContext.Judges.Update(judge);
            await _applicationDbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Judge>> GetAllJudgeByJudgeTypeAsync(string judgeType, GetAllJudgeByJudgeTypeQuery request)
        { 
            var baseQuery = _applicationDbContext.Judges.Include(x => x.Language).Where(c => c.JudgeType == judgeType && c.IsDeleted == false).AsQueryable();
            var query = DynamicSearchHelper.ApplyDynamicFilters<Judge, GetAllJudgeByJudgeTypeQuery>(baseQuery, request);
            return await query.ToListAsync();
        }
        

        public async Task<Judge> GetJudgeByIdAsync(int judgeId)
        { 
            var content = await _applicationDbContext.Judges.FindAsync(judgeId);
            return content;
        }

        public async Task<Judge> UpdateJudgeAsync(Judge judge)
        { 
            judge.UpdatedAt = DateTime.Now;
            judge.UpdatedBy = int.Parse(_loggedInUserService.UserId);
            _applicationDbContext.Judges.Update(judge);
            await _applicationDbContext.SaveChangesAsync();
            return judge;
        }
    }
}
