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
        public string RoomCount { get; set; }
        public int? MaxBuildingAge { get; set; }
        public string HeatingType { get; set; }
        public string ParkingType { get; set; }
        public string Elevator { get; set; }
        public string Furnished { get; set; }
        public string Balcony { get; set; }
        public string Site { get; set; }
        public string Sort { get; set; }
    }
}
