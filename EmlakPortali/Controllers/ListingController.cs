using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.FileProviders;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ListingController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        ResultModel _result = new ResultModel();

        public ListingController(ListingRepository listingRepository, CategoryRepository categoryRepository, IMapper mapper, INotyfService notyf, IFileProvider fileProvider)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        public async Task<IActionResult> Index()
        {
            var listings = await _listingRepository.GetAllWithCategoryAsync();
            var listingModels = _mapper.Map<List<ListingModel>>(listings);
            foreach (var item in listingModels)
            {
                item.CategoryName = listings.First(x => x.Id == item.Id).Category.Name;
            }
            return View(listingModels);
        }

        public async Task<IActionResult> Add()
        {
            await LoadCategories();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(ListingModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(model);
            }

            var listing = new Listing();
            listing.Title = model.Title;
            listing.Description = model.Description;
            listing.Price = model.Price;
            listing.ListingType = model.ListingType;
            listing.RoomCount = model.RoomCount;
            listing.SquareMeter = model.SquareMeter;
            listing.City = model.City;
            listing.District = model.District;
            listing.CategoryId = model.CategoryId;
            listing.IsActive = model.IsActive;
            listing.PhotoUrl = SavePhoto(model.PhotoFile, "no-img.png");
            listing.Created = DateTime.Now;
            listing.Updated = DateTime.Now;
            await _listingRepository.AddAsync(listing);

            _notyf.Success("İlan Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var listing = await _listingRepository.GetByIdAsync(id);
            var listingModel = _mapper.Map<ListingModel>(listing);
            await LoadCategories();
            return View(listingModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ListingModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories();
                return View(model);
            }

            var listing = await _listingRepository.GetByIdAsync(model.Id);
            listing.Title = model.Title;
            listing.Description = model.Description;
            listing.Price = model.Price;
            listing.ListingType = model.ListingType;
            listing.RoomCount = model.RoomCount;
            listing.SquareMeter = model.SquareMeter;
            listing.City = model.City;
            listing.District = model.District;
            listing.CategoryId = model.CategoryId;
            listing.IsActive = model.IsActive;
            listing.PhotoUrl = SavePhoto(model.PhotoFile, listing.PhotoUrl);
            listing.Updated = DateTime.Now;
            await _listingRepository.UpdateAsync(listing);

            _notyf.Success("İlan Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var listing = await _listingRepository.GetByIdAsync(id);
            var listingModel = _mapper.Map<ListingModel>(listing);
            return View(listingModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ListingModel model)
        {
            await _listingRepository.DeleteAsync(model.Id);
            _notyf.Success("İlan Silindi");
            return RedirectToAction("Index");
        }

        // AJAX: ilanı aktif / pasif yapar
        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id)
        {
            var listing = await _listingRepository.GetByIdAsync(id);
            if (listing == null)
            {
                _result.Status = false;
                _result.Message = "İlan Bulunamadı!";
                return Json(_result);
            }
            listing.IsActive = !listing.IsActive;
            listing.Updated = DateTime.Now;
            await _listingRepository.UpdateAsync(listing);

            _result.Status = listing.IsActive;
            _result.Message = listing.IsActive ? "İlan Yayına Alındı" : "İlan Yayından Kaldırıldı";
            return Json(_result);
        }

        private async Task LoadCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories.Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString()
            }).ToList();
        }

        // fotoğraf seçildiyse wwwroot/listingPhotos klasörüne kaydeder
        private string SavePhoto(IFormFile photoFile, string oldPhoto)
        {
            if (photoFile == null)
            {
                return oldPhoto;
            }
            var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
            var filename = Guid.NewGuid().ToString() + Path.GetExtension(photoFile.FileName);
            var photoPath = Path.Combine(rootFolder.First(x => x.Name == "listingPhotos").PhysicalPath, filename);
            using var stream = new FileStream(photoPath, FileMode.Create);
            photoFile.CopyTo(stream);
            return filename;
        }
    }
}
