using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class MessageRepository : GenericRepository<Message>
    {
        public MessageRepository(AppDbContext context) : base(context)
        {
        }
    }
}
