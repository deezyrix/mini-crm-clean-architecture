using Domain.Common;
using Domain.Deals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Deals.CreateDeal
{
    public class CreateDealHandler
    {
        private readonly IDealRepository _dealRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateDealHandler(IDealRepository dealRepository, IUnitOfWork unitOfWork)
        {
            _dealRepository = dealRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateDealCommand command)
        {
            var deal = Deal.Create(
                command.CustomerId,
                command.Title,
                command.Amount);

            await _dealRepository.Add(deal);
            await _unitOfWork.SaveChangesAsync();

            return deal.Id;
        }
    }
}
