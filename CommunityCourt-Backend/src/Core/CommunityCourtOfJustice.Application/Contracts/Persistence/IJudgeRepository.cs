using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Features.Judges.Query.GetAllJudgeByJudgeType;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence
{
    public interface IJudgeRepository
    {
        Task<Judge> AddJudgeAsync(Judge judge);
        Task<IEnumerable<Judge>> GetAllJudgeByJudgeTypeAsync(string judgeType,GetAllJudgeByJudgeTypeQuery request);
        Task<Judge> UpdateJudgeAsync(Judge judge);
        Task<Judge> GetJudgeByIdAsync(int judgeId);
        Task<bool> DeletedJudgeAsync(Judge judge);

    }
}
