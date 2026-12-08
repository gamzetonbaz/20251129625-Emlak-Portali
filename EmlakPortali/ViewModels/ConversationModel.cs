using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class ConversationModel : BaseModel
    {
        public int ListingId { get; set; }

        [Display(Name = "İlan")]
        public string ListingTitle { get; set; }

        public string ListingPhotoUrl { get; set; }

        public decimal ListingPrice { get; set; }

        public string UserId { get; set; }

        [Display(Name = "Üye")]
        public string UserFullName { get; set; }

        public string UserPhotoUrl { get; set; }

        public string UserEmail { get; set; }

        public string UserPhone { get; set; }

        [Display(Name = "Son Mesaj")]
        public string LastMessage { get; set; }

        [Display(Name = "Son Mesaj Tarihi")]
        public DateTime LastMessageDate { get; set; }

        [Display(Name = "Okunmamış")]
        public int UnreadCount { get; set; }

        public List<MessageModel> Messages { get; set; } = new List<MessageModel>();

        public static ConversationModel Create(EmlakPortali.Models.Conversation conversation, bool forAgent)
        {
            var model = new ConversationModel();
            model.Id = conversation.Id;
            model.Created = conversation.Created;
            model.ListingId = conversation.ListingId;
            model.ListingTitle = conversation.Listing.Title;
            model.ListingPhotoUrl = conversation.Listing.PhotoUrl;
            model.ListingPrice = conversation.Listing.Price;
            model.UserId = conversation.UserId;
            if (conversation.User != null)
            {
                model.UserFullName = conversation.User.FullName;
                model.UserPhotoUrl = conversation.User.PhotoUrl;
                model.UserEmail = conversation.User.Email;
                model.UserPhone = conversation.User.PhoneNumber;
            }
            model.LastMessageDate = conversation.LastMessageDate;
            var lastMessage = conversation.Messages.OrderByDescending(x => x.Id).FirstOrDefault();
            model.LastMessage = lastMessage != null ? (lastMessage.FromAgent ? "Siz: " : "") + lastMessage.Text : "";
            if (!forAgent && lastMessage != null)
            {
                model.LastMessage = (lastMessage.FromAgent ? "Gamze Emlak: " : "Siz: ") + lastMessage.Text;
            }
            model.UnreadCount = conversation.Messages.Count(x => !x.IsRead && x.FromAgent != forAgent);
            return model;
        }
    }
}
