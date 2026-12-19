using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Invictus.Application.Abstractions.Repositories.Generic
{
    public interface IGenericRepository<T> where T : class
    {
        // ID-yə görə birini gətir
        Task<T> GetByIdAsync(int id);

        // Hamısını gətir
        Task<IEnumerable<T>> GetAllAsync();

        // Şərtə görə axtar (Məs: "Adı Əli olanları gətir")
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        // Yarat (Add)
        Task AddAsync(T entity);

        // Sil (Delete)
        void Delete(T entity);

        // Yenilə (Update)
        void Update(T entity);
    }
}
