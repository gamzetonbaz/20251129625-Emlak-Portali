namespace EmlakPortali.Models
{
    public class Conversation : BaseEntity
    {
        public int ListingId { get; set; }
        public Listing Listing { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }

        public DateTime LastMessageDate { get; set; }

        public List<Message> Messages { get; set; }
    }
}
