using Microsoft.EntityFrameworkCore;
using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class MessageRepository : GenericRepository<Message>
    {
        public MessageRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Message>> GetAllWithListingAsync()
        {
            return await _context.Messages.Include(x => x.Listing).OrderByDescending(x => x.Id).ToListAsync();
        }
    }
}
