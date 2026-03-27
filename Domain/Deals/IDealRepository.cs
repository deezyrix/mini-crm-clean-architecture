using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Deals
{
    public interface IDealRepository
    {
        Task Add(Deal deal);
        Task<Deal?> Get(Guid id);
        Task Update(Deal deal);

    }
}
