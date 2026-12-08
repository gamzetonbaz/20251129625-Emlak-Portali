namespace EmlakPortali.Models
{
    public class Message : BaseEntity
    {
        public int ConversationId { get; set; }
        public Conversation Conversation { get; set; }

        public string SenderId { get; set; }
        public AppUser Sender { get; set; }

        public string Text { get; set; }
        public bool IsRead { get; set; }
        public bool FromAgent { get; set; }
    }
}
