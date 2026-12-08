namespace EmlakPortali.Models
{
    public class ListingPhoto : BaseEntity
    {
        public string PhotoUrl { get; set; }
        public int ListingId { get; set; }
        public Listing Listing { get; set; }
    }
}
