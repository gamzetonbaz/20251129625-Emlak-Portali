using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class MessageModel : BaseModel
    {
        public int ConversationId { get; set; }

        public string SenderId { get; set; }

        [Display(Name = "Gönderen")]
        public string SenderName { get; set; }

        [Display(Name = "Mesaj")]
        [Required(ErrorMessage = "Mesaj Giriniz!")]
        public string Text { get; set; }

        [Display(Name = "Okundu")]
        public bool IsRead { get; set; }

        public bool FromAgent { get; set; }
    }
}
