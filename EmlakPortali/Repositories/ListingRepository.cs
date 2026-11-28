using Microsoft.EntityFrameworkCore;
using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class ListingRepository : GenericRepository<Listing>
    {
        public ListingRepository(AppDbContext context) : base(context)
        {
        }

        // ilanları kategorisiyle beraber getirir
        public async Task<List<Listing>> GetAllWithCategoryAsync()
        {
            return await _context.Listings.Include(x => x.Category).OrderByDescending(x => x.Id).ToListAsync();
        }
    }
}
