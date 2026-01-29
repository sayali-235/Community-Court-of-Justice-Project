using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityCourtOfJustice.Application.Dtos.HeaderDto;
using CommunityCourtOfJustice.Application.Features.Header.FAQs.Query.GetAllFAQ;
using CommunityCourtOfJustice.Application.Features.Header.Query.GetHeader;
using CommunityCourtOfJustice.Domain.Entities;

namespace CommunityCourtOfJustice.Application.Contracts.Persistence {
    public interface IHeaderRepository {
        Task<IEnumerable<CourtInformation>> GetHeaderAsync();
        Task<IEnumerable<HeaderDto>> GetAllHeaderAsync(GetAllHeaderQuery request, CancellationToken cancellationToken);
        Task<CourtInformation> AddHeaderAsync(CourtInformation header);
        Task<CourtInformation> UpdateHeaderAsync(CourtInformation header);
        Task<CourtInformation> GetHeaderByIdAsync(int headerId);
        Task<bool> DeleteHeaderAsync(CourtInformation header);

        //FAQ
        Task<IEnumerable<FAQ>> GetAllFAQsAsync(GetAllFAQQuery request);
        Task<FAQ> GetFAQByIdAsync(int faqId);
        Task<FAQ> AddFAQAsync(FAQ faq);
        Task<FAQ> UpdateFAQAsync(FAQ faq);
        Task<bool> DeleteFAQAsync(FAQ faq);


    }
}
