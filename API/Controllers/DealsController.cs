using API.Contracts.Deals;
using Application.Deals.AddNote;
using Application.Deals.ChangeDealStage;
using Application.Deals.CreateDeal;
using Domain.Deals;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/deals")]
    public class DealsController : ControllerBase
    {
        private readonly CreateDealHandler _createDealHandler;
        private readonly ChangeDealStageHandler _changeDealStageHandler;
        private readonly AddNoteHandler _addNoteHandler;

        public DealsController(
            CreateDealHandler createDealHandler,
            ChangeDealStageHandler changeDealStageHandler,
            AddNoteHandler addNoteHandler)
        {
            _createDealHandler = createDealHandler;
            _changeDealStageHandler = changeDealStageHandler;
            _addNoteHandler = addNoteHandler;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDealRequest request)
        { 
            var command = new CreateDealCommand()
            {
                CustomerId = request.CustomerId,
                Title = request.Title,
                Amount = request.Amount,
            };

            var id = await _createDealHandler.Handle(command);

            return Ok(id); // Ok, 'deal ID'
        }

        [HttpPatch("{id}/stage")]
        public async Task<IActionResult> ChangeStage(
            Guid id,
            ChangeDealStageRequest request)
        {
            // из строки в enum
            if (!Enum.TryParse<DealStage>(request.NewStage, true, out DealStage stage))
                return BadRequest("Invalid stage");

            var command = new ChangeDealStageCommand
            {
                DealId = id,
                NewStage = stage
            };

            await _changeDealStageHandler.Handle(command);

            return NoContent();
        }

        // TODO: пофиксить "expected to affect 1 row(s), but actually affected 0 row(s)"

        //[HttpPost("{id}/notes")]
        //public async Task<IActionResult> AddNote(
        //    Guid id,
        //    AddNoteCommand command)
        //{
        //    command.DealId = id;

        //    await _addNoteHandler.Handle(command);

        //    return NoContent();
        //}
    }
}
