using LibraryService.WebAPI.Data;
using LibraryService.WebAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Services
{
    public class FraudService : IFraudService
    {
        private readonly LibraryContext _libraryContext;

        public FraudService(LibraryContext libraryContext)
        {
            _libraryContext = libraryContext;
        }

        public async Task<IEnumerable<Fraud>> GetAll()
        {
            return await _libraryContext.Frauds
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<Fraud> Add(Fraud fraud)
        {
            fraud.CreatedAt = DateTime.UtcNow;

            await _libraryContext.Frauds.AddAsync(fraud);
            await _libraryContext.SaveChangesAsync();

            return fraud;
        }
    }

    public interface IFraudService
    {
        Task<IEnumerable<Fraud>> GetAll();

        Task<Fraud> Add(Fraud fraud);
    }
}
