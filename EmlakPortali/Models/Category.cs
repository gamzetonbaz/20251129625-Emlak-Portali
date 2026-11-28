namespace EmlakPortali.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; }

        public List<Listing> Listings { get; set; }
    }
}
