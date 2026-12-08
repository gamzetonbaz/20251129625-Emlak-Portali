using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class RoleModel
    {
        public string Id { get; set; }

        [Display(Name = "Rol Adı")]
        [Required(ErrorMessage = "Rol Adı Giriniz!")]
        [StringLength(30, ErrorMessage = "Rol Adı En Fazla 30 Karakter Olmalıdır!")]
        public string Name { get; set; }

        [Display(Name = "Kullanıcı Sayısı")]
        public int UserCount { get; set; }
    }
}
