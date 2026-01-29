using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using CommunityCourtOfJustice.Application.Contracts.Persistence;
using CommunityCourtOfJustice.Domain.Entities;
using MediatR;

namespace CommunityCourtOfJustice.Application.Features.NewsAndUpdates.Command.CreateNewsAndUpdates
{
    public class CreateNewsAndUpdatesCommandHandler : IRequestHandler<CreateNewsAndUpdatesCommand, int>
    {
        private readonly INewsAndUpdatesRepository _repository;
        private readonly IMapper _mapper;

        public CreateNewsAndUpdatesCommandHandler(INewsAndUpdatesRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<int> Handle(CreateNewsAndUpdatesCommand request, CancellationToken cancellationToken)
        {
            var newsEntity = _mapper.Map<NewsAndUpdate>(request.NewsDto);
            return await _repository.AddAsync(newsEntity, cancellationToken);
        }
    }
}
