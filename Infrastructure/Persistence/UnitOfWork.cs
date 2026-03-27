using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    // Задел под общую транзакцию (EF Core + Dapper)
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CrmDbContext _context;

        public UnitOfWork(CrmDbContext context)
        {
            _context = context;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
