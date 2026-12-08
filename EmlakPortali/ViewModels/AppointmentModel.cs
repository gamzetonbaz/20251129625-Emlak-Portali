namespace EmlakPortali.ViewModels
{
    public class AppointmentModel : BaseModel
    {
        public string CustomerName { get; set; }
        public string Phone { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Note { get; set; }
        public int Status { get; set; }
        public int ListingId { get; set; }
        public string ListingTitle { get; set; }
    }
}
