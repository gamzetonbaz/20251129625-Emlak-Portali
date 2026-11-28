namespace EmlakPortali.Models
{
    // İlan tablosu
    public class Listing : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        // Satılık / Kiralık
        public string ListingType { get; set; }

        // 3+1, 2+1 gibi
        public string RoomCount { get; set; }
        public int SquareMeter { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string PhotoUrl { get; set; }
        public int ViewCount { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}
