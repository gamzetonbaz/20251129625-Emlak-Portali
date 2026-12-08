namespace EmlakPortali.Models
{
    public class Favorite : BaseEntity
    {
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public int ListingId { get; set; }
        public Listing Listing { get; set; }
    }
}
