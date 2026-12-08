using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class UserModel
    {
        public string Id { get; set; }

        [Display(Name = "Adı Soyadı")]
        [Required(ErrorMessage = "Adı Soyadı Giriniz!")]
        public string FullName { get; set; }

        [Display(Name = "Kullanıcı Adı")]
        public string UserName { get; set; }

        [Display(Name = "E-Posta")]
        [Required(ErrorMessage = "E-Posta Giriniz!")]
        [EmailAddress(ErrorMessage = "Geçerli Bir E-Posta Giriniz!")]
        public string Email { get; set; }

        [Display(Name = "Fotoğraf")]
        public string PhotoUrl { get; set; }

        [Display(Name = "Kayıt Tarihi")]
        public DateTime Created { get; set; }

        [Display(Name = "Roller")]
        public List<string> Roles { get; set; } = new List<string>();

        [Display(Name = "Kilitli")]
        public bool IsLocked { get; set; }
    }
}
