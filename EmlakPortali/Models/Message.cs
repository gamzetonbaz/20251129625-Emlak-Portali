namespace EmlakPortali.Models
{
    // İlan detay sayfasından gönderilen mesajlar
    public class Message : BaseEntity
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Text { get; set; }
        public bool IsRead { get; set; }

        public int? ListingId { get; set; }
        public Listing Listing { get; set; }
    }
}
