using Domain.Deals;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class DealRepository : IDealRepository
    {
        private readonly CrmDbContext _context;

        public DealRepository(CrmDbContext context)
        {
            _context = context;
        }

        public async Task Add(Deal deal)
        {
            await _context.Deals.AddAsync(deal);
        }

        public async Task<Deal?> Get(Guid id)
        {
            return await _context.Deals 
                .Include("_notes")
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public Task Update(Deal deal)
        {
            
            return Task.CompletedTask;
        }
    }
}
