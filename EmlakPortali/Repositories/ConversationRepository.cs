using Microsoft.EntityFrameworkCore;
using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class ConversationRepository : GenericRepository<Conversation>
    {
        public ConversationRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Conversation>> GetAllWithDetailsAsync()
        {
            return await _context.Conversations.Include(x => x.Listing).Include(x => x.User).Include(x => x.Messages).OrderByDescending(x => x.LastMessageDate).ToListAsync();
        }

        public async Task<List<Conversation>> GetByUserIdAsync(string userId)
        {
            return await _context.Conversations.Include(x => x.Listing).Include(x => x.Messages).Where(x => x.UserId == userId).OrderByDescending(x => x.LastMessageDate).ToListAsync();
        }

        public async Task<Conversation> GetWithMessagesAsync(int id)
        {
            return await _context.Conversations.Include(x => x.Listing).Include(x => x.User).Include(x => x.Messages).ThenInclude(x => x.Sender).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
