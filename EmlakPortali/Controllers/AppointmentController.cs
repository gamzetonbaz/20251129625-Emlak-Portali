using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AppointmentController : Controller
    {
        private readonly AppointmentRepository _appointmentRepository;
        private readonly ListingRepository _listingRepository;
        private readonly IMapper _mapper;
        ResultModel _result = new ResultModel();

        public AppointmentController(AppointmentRepository appointmentRepository, ListingRepository listingRepository, IMapper mapper)
        {
            _appointmentRepository = appointmentRepository;
            _listingRepository = listingRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var listings = await _listingRepository.GetAllAsync();
            ViewBag.Listings = listings.OrderBy(x => x.Title).Select(x => new SelectListItem
            {
                Text = x.Title + " (" + x.City + ")",
                Value = x.Id.ToString()
            }).ToList();
            return View();
        }

        public async Task<IActionResult> List()
        {
            var appointments = await _appointmentRepository.GetAllWithListingAsync();
            var appointmentModels = _mapper.Map<List<AppointmentModel>>(appointments);
            foreach (var item in appointmentModels)
            {
                item.ListingTitle = appointments.First(x => x.Id == item.Id).Listing.Title;
            }
            return Json(appointmentModels);
        }

        public async Task<IActionResult> GetById(int id)
        {
            var appointment = await _appointmentRepository.GetByIdAsync(id);
            var appointmentModel = _mapper.Map<AppointmentModel>(appointment);
            return Json(appointmentModel);
        }

        [HttpPost]
        public async Task<IActionResult> AddUpdate(AppointmentModel model)
        {
            if (string.IsNullOrWhiteSpace(model.CustomerName) || model.ListingId == 0)
            {
                _result.Status = false;
                _result.Message = "Müşteri Adı ve İlan Seçiniz!";
                return Json(_result);
            }

            if (model.Id == 0)
            {
                var appointment = new Appointment();
                appointment.CustomerName = model.CustomerName;
                appointment.Phone = model.Phone;
                appointment.AppointmentDate = model.AppointmentDate;
                appointment.Note = model.Note;
                appointment.Status = model.Status;
                appointment.ListingId = model.ListingId;
                appointment.IsActive = true;
                appointment.Created = DateTime.Now;
                appointment.Updated = DateTime.Now;
                await _appointmentRepository.AddAsync(appointment);
                _result.Status = true;
                _result.Message = "Randevu Eklendi";
            }
            else
            {
                var appointment = await _appointmentRepository.GetByIdAsync(model.Id);
                appointment.CustomerName = model.CustomerName;
                appointment.Phone = model.Phone;
                appointment.AppointmentDate = model.AppointmentDate;
                appointment.Note = model.Note;
                appointment.Status = model.Status;
                appointment.ListingId = model.ListingId;
                appointment.Updated = DateTime.Now;
                await _appointmentRepository.UpdateAsync(appointment);
                _result.Status = true;
                _result.Message = "Randevu Güncellendi";
            }
            return Json(_result);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _appointmentRepository.DeleteAsync(id);
            _result.Status = true;
            _result.Message = "Randevu Silindi";
            return Json(_result);
        }
    }
}
