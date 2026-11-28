using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class MessageModel : BaseModel
    {
        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        public string Phone { get; set; }

        [Display(Name = "Mesaj")]
        [Required(ErrorMessage = "Mesaj Giriniz!")]
        public string Text { get; set; }

        [Display(Name = "Okundu")]
        public bool IsRead { get; set; }

        public int? ListingId { get; set; }

        [Display(Name = "İlan")]
        public string ListingTitle { get; set; }
    }
}
