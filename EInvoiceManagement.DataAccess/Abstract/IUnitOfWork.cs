using System;
using System.Threading.Tasks;

namespace EInvoiceManagement.DataAccess.Abstract
{
    // UnitOfWork sınıfının uyması gereken kuralları belirler.
    public interface IUnitOfWork : IDisposable
    {
        // repository oluştur
        IGenericRepository<T> Repository<T>() where T : class;

        // SaveChanges
        Task<int> CommitAsync();
    }
}