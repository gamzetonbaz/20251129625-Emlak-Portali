using Microsoft.EntityFrameworkCore;
using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class ListingRepository : GenericRepository<Listing>
    {
        public ListingRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Listing>> GetAllWithCategoryAsync()
        {
            return await _context.Listings.Include(x => x.Category).OrderByDescending(x => x.Id).ToListAsync();
        }

        public async Task<Listing> GetByIdWithPhotosAsync(int id)
        {
            return await _context.Listings.Include(x => x.Category).Include(x => x.Photos).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
