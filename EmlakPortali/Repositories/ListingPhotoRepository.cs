using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class ListingPhotoRepository : GenericRepository<ListingPhoto>
    {
        public ListingPhotoRepository(AppDbContext context) : base(context)
        {
        }
    }
}
