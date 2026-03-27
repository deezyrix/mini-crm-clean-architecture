using Domain.Common;
using Domain.Deals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Deals.AddNote
{
    public class AddNoteHandler
    {
        private readonly IDealRepository _dealRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AddNoteHandler(IDealRepository dealRepository, IUnitOfWork unitOfWork)
        {
            _dealRepository = dealRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(AddNoteCommand command)
        {
            var deal = await _dealRepository.Get(command.DealId);

            if (deal is null)
                throw new Exception("Deal not found");

            deal.AddNote(command.Text, command.UserId);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
