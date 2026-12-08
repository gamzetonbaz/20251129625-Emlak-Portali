using System.ComponentModel.DataAnnotations;

namespace EmlakPortali.ViewModels
{
    public class ListingModel : BaseModel
    {
        [Display(Name = "İlan Başlığı")]
        [Required(ErrorMessage = "İlan Başlığı Giriniz!")]
        [StringLength(100, ErrorMessage = "Başlık En Fazla 100 Karakter Olmalıdır!")]
        public string Title { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama Giriniz!")]
        public string Description { get; set; }

        [Display(Name = "Fiyat (TL)")]
        [Required(ErrorMessage = "Fiyat Giriniz!")]
        [Range(1, 1000000000, ErrorMessage = "Geçerli Bir Fiyat Giriniz!")]
        public decimal Price { get; set; }

        [Display(Name = "İlan Tipi")]
        [Required(ErrorMessage = "İlan Tipi Seçiniz!")]
        public string ListingType { get; set; }

        [Display(Name = "Oda Sayısı")]
        [Required(ErrorMessage = "Oda Sayısı Giriniz!")]
        public string RoomCount { get; set; }

        [Display(Name = "Metrekare")]
        [Required(ErrorMessage = "Metrekare Giriniz!")]
        [Range(1, 100000, ErrorMessage = "Geçerli Bir Metrekare Giriniz!")]
        public int SquareMeter { get; set; }

        [Display(Name = "İl")]
        [Required(ErrorMessage = "İl Giriniz!")]
        public string City { get; set; }

        [Display(Name = "İlçe")]
        [Required(ErrorMessage = "İlçe Giriniz!")]
        public string District { get; set; }

        [Display(Name = "Bina Yaşı")]
        [Range(0, 200, ErrorMessage = "Geçerli Bir Bina Yaşı Giriniz!")]
        public int BuildingAge { get; set; }

        [Display(Name = "Bulunduğu Kat")]
        public string Floor { get; set; }

        [Display(Name = "Banyo Sayısı")]
        [Range(0, 20, ErrorMessage = "Geçerli Bir Banyo Sayısı Giriniz!")]
        public int BathroomCount { get; set; }

        [Display(Name = "Isıtma")]
        [Required(ErrorMessage = "Isıtma Tipi Seçiniz!")]
        public string HeatingType { get; set; }

        [Display(Name = "Otopark")]
        [Required(ErrorMessage = "Otopark Durumu Seçiniz!")]
        public string ParkingType { get; set; }

        [Display(Name = "Asansör Var")]
        public bool HasElevator { get; set; }

        [Display(Name = "Eşyalı")]
        public bool IsFurnished { get; set; }

        [Display(Name = "Balkon Var")]
        public bool HasBalcony { get; set; }

        [Display(Name = "Site İçerisinde")]
        public bool InSite { get; set; }

        [Display(Name = "Fotoğraf")]
        public string PhotoUrl { get; set; }

        [Display(Name = "Kapak Fotoğrafı")]
        public IFormFile PhotoFile { get; set; }

        [Display(Name = "Görüntülenme")]
        public int ViewCount { get; set; }

        [Display(Name = "Kategori")]
        [Required(ErrorMessage = "Kategori Seçiniz!")]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        [Display(Name = "Galeri Fotoğrafları")]
        public List<IFormFile> GalleryFiles { get; set; }

        public List<ListingPhotoModel> Photos { get; set; }

        public bool IsFavorite { get; set; }
    }
}
