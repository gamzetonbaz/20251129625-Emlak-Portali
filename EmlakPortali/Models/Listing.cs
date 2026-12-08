namespace EmlakPortali.Models
{
    public class Listing : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ListingType { get; set; }
        public string RoomCount { get; set; }
        public int SquareMeter { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string PhotoUrl { get; set; }
        public int ViewCount { get; set; }

        public int BuildingAge { get; set; }
        public string Floor { get; set; }
        public int BathroomCount { get; set; }
        public string HeatingType { get; set; }
        public string ParkingType { get; set; }
        public bool HasElevator { get; set; }
        public bool IsFurnished { get; set; }
        public bool HasBalcony { get; set; }
        public bool InSite { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }

        public List<ListingPhoto> Photos { get; set; }
    }
}
