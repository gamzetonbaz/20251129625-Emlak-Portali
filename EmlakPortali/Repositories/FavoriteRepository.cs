using Microsoft.EntityFrameworkCore;
using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class FavoriteRepository : GenericRepository<Favorite>
    {
        public FavoriteRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Favorite>> GetByUserIdAsync(string userId)
        {
            return await _context.Favorites.Include(x => x.Listing).ThenInclude(x => x.Category).Where(x => x.UserId == userId).OrderByDescending(x => x.Id).ToListAsync();
        }
    }
}
