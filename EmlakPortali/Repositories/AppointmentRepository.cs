using Microsoft.EntityFrameworkCore;
using EmlakPortali.Models;

namespace EmlakPortali.Repositories
{
    public class AppointmentRepository : GenericRepository<Appointment>
    {
        public AppointmentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Appointment>> GetAllWithListingAsync()
        {
            return await _context.Appointments.Include(x => x.Listing).OrderBy(x => x.AppointmentDate).ToListAsync();
        }
    }
}
