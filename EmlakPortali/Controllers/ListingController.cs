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
        private readonly ListingPhotoRepository _listingPhotoRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        ResultModel _result = new ResultModel();

        public ListingController(ListingRepository listingRepository, CategoryRepository categoryRepository, ListingPhotoRepository listingPhotoRepository, IMapper mapper, INotyfService notyf, IFileProvider fileProvider)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _listingPhotoRepository = listingPhotoRepository;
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

        public async Task<IActionResult> Search(string q)
        {
            var listings = await _listingRepository.GetAllWithCategoryAsync();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var text = q.ToLower();
                listings = listings.Where(x => x.Title.ToLower().Contains(text) || x.City.ToLower().Contains(text) || x.District.ToLower().Contains(text)).ToList();
            }
            var listingModels = _mapper.Map<List<ListingModel>>(listings);
            foreach (var item in listingModels)
            {
                item.CategoryName = listings.First(x => x.Id == item.Id).Category.Name;
            }
            return Json(listingModels);
        }

        public async Task<IActionResult> Add()
        {
            await LoadCategories();
            return View(new ListingModel { IsActive = true, HeatingType = "Kombi (Doğalgaz)", ParkingType = "Yok" });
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
            listing.BuildingAge = model.BuildingAge;
            listing.Floor = model.Floor;
            listing.BathroomCount = model.BathroomCount;
            listing.HeatingType = model.HeatingType;
            listing.ParkingType = model.ParkingType;
            listing.HasElevator = model.HasElevator;
            listing.IsFurnished = model.IsFurnished;
            listing.HasBalcony = model.HasBalcony;
            listing.InSite = model.InSite;
            listing.CategoryId = model.CategoryId;
            listing.IsActive = model.IsActive;
            listing.PhotoUrl = SavePhoto(model.PhotoFile, "no-img.png");
            listing.Created = DateTime.Now;
            listing.Updated = DateTime.Now;
            await _listingRepository.AddAsync(listing);

            await SaveGallery(model.GalleryFiles, listing.Id);

            _notyf.Success("İlan Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var listing = await _listingRepository.GetByIdWithPhotosAsync(id);
            var listingModel = _mapper.Map<ListingModel>(listing);
            listingModel.Photos = _mapper.Map<List<ListingPhotoModel>>(listing.Photos.OrderBy(x => x.Id).ToList());
            await LoadCategories();
            return View(listingModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ListingModel model)
        {
            if (!ModelState.IsValid)
            {
                var photos = _listingPhotoRepository.Where(x => x.ListingId == model.Id).OrderBy(x => x.Id).ToList();
                model.Photos = _mapper.Map<List<ListingPhotoModel>>(photos);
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
            listing.BuildingAge = model.BuildingAge;
            listing.Floor = model.Floor;
            listing.BathroomCount = model.BathroomCount;
            listing.HeatingType = model.HeatingType;
            listing.ParkingType = model.ParkingType;
            listing.HasElevator = model.HasElevator;
            listing.IsFurnished = model.IsFurnished;
            listing.HasBalcony = model.HasBalcony;
            listing.InSite = model.InSite;
            listing.CategoryId = model.CategoryId;
            listing.IsActive = model.IsActive;
            listing.PhotoUrl = SavePhoto(model.PhotoFile, listing.PhotoUrl);
            listing.Updated = DateTime.Now;
            await _listingRepository.UpdateAsync(listing);

            await SaveGallery(model.GalleryFiles, listing.Id);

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

        [HttpPost]
        public async Task<IActionResult> DeletePhoto(int id)
        {
            var photo = await _listingPhotoRepository.GetByIdAsync(id);
            if (photo == null)
            {
                _result.Status = false;
                _result.Message = "Fotoğraf Bulunamadı!";
                return Json(_result);
            }
            await _listingPhotoRepository.DeleteAsync(id);
            _result.Status = true;
            _result.Message = "Fotoğraf Silindi";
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

        private async Task SaveGallery(List<IFormFile> files, int listingId)
        {
            if (files == null)
            {
                return;
            }
            foreach (var file in files)
            {
                var photo = new ListingPhoto();
                photo.ListingId = listingId;
                photo.PhotoUrl = SavePhoto(file, null);
                photo.IsActive = true;
                photo.Created = DateTime.Now;
                photo.Updated = DateTime.Now;
                await _listingPhotoRepository.AddAsync(photo);
            }
        }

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
