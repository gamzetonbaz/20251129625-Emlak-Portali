using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class CategoryModel : BaseModel
    {
        [Display(Name = "Kategori Adı")]
        [Required(ErrorMessage = "Kategori Adı Giriniz!")]
        [StringLength(50, ErrorMessage = "Kategori Adı En Fazla 50 Karakter Olmalıdır!")]
        public string Name { get; set; }

        public int ListingCount { get; set; }
    }
}
