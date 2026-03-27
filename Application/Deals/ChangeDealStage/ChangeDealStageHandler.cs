using Domain.Common;
using Domain.Deals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Deals.ChangeDealStage
{
    public class ChangeDealStageHandler
    {
        private readonly IDealRepository _dealRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ChangeDealStageHandler(IDealRepository dealRepository, IUnitOfWork unitOfWork)
        {
            _dealRepository = dealRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(ChangeDealStageCommand command)
        {
            var deal = await _dealRepository.Get(command.DealId);

            if (deal is null)
                throw new Exception("Deal not found");

            deal.ChangeStage(command.NewStage);

            await _dealRepository.Update(deal); 
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
