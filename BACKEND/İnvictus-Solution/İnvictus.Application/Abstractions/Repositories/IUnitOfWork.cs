using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        // Bütün dəyişiklikləri bazaya yazan metod
        Task<int> SaveChangesAsync();
    }
}
