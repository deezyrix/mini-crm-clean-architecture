using Domain.Deals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Deals.ChangeDealStage
{
    public class ChangeDealStageCommand
    {
        public Guid DealId { get; set; }
        public DealStage NewStage { get; set; }
    }
}
