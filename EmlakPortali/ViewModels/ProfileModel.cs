using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class ProfileModel
    {
        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli Bir E-Posta Giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Telefon")]
        public string PhoneNumber { get; set; }

        public string PhotoUrl { get; set; }

        [Display(Name = "Yeni Fotoğraf")]
        public IFormFile PhotoFile { get; set; }
    }
}
