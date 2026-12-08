namespace EmlakPortali.ViewModels
{
    public class FilterModel
    {
        public int CategoryId { get; set; }
        public string ListingType { get; set; }
        public string City { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? MinSquareMeter { get; set; }
        public int? MaxSquareMeter { get; set; }
        public int? MaxBuildingAge { get; set; }
        public List<string> RoomCounts { get; set; } = new List<string>();
        public List<string> HeatingTypes { get; set; } = new List<string>();
        public List<string> ParkingTypes { get; set; } = new List<string>();
        public List<string> Furnished { get; set; } = new List<string>();
        public bool Elevator { get; set; }
        public bool Balcony { get; set; }
        public bool Site { get; set; }
        public string Sort { get; set; }
    }
}
