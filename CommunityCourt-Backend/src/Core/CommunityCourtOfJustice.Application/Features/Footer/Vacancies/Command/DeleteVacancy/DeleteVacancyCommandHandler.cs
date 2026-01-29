using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.Footer.Vacancies.Command.DeleteVacancy
{
    public class DeleteVacancyCommandHandler : IRequestHandler<DeleteVacancyCommand, bool>
    {
        private readonly IFooterRepository _footerRepository;
        private readonly IMapper _mapper;

        public DeleteVacancyCommandHandler(IFooterRepository footerRepository, IMapper mapper)
        {
            _footerRepository = footerRepository;
            _mapper = mapper;
        }
        public async Task<bool> Handle(DeleteVacancyCommand request, CancellationToken cancellationToken)
        {
            var getVacancy = await _footerRepository.GetVacancyById(request.vacancyId);
            if (getVacancy == null)
            {
                throw new Exception("not found");
            }
            var result = await _footerRepository.DeleteVacancy(getVacancy);
            return result;
        }
    }
}
