using System.Diagnostics;
using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.FileProviders;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly ConversationRepository _conversationRepository;
        private readonly MessageRepository _messageRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IHubContext<EmlakHub> _hubContext;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        ResultModel _result = new ResultModel();

        public HomeController(ListingRepository listingRepository, CategoryRepository categoryRepository, ConversationRepository conversationRepository, MessageRepository messageRepository, FavoriteRepository favoriteRepository, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IHubContext<EmlakHub> hubContext, IMapper mapper, INotyfService notyf, IFileProvider fileProvider)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _conversationRepository = conversationRepository;
            _messageRepository = messageRepository;
            _favoriteRepository = favoriteRepository;
            _userManager = userManager;
            _signInManager = signInManager;
            _hubContext = hubContext;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        public async Task<IActionResult> Index()
        {
            var listings = await _listingRepository.GetAllWithCategoryAsync();
            listings = listings.Where(x => x.IsActive).ToList();

            var categories = await _categoryRepository.GetAllAsync();
            var categoryModels = _mapper.Map<List<CategoryModel>>(categories.Where(x => x.IsActive).ToList());
            foreach (var item in categoryModels)
            {
                item.ListingCount = listings.Count(x => x.CategoryId == item.Id);
            }
            ViewBag.Categories = categoryModels;
            ViewBag.ListingCount = listings.Count;
            ViewBag.CityCount = listings.Select(x => x.City).Distinct().Count();

            var lastListings = _mapper.Map<List<ListingModel>>(listings.Take(6).ToList());
            foreach (var item in lastListings)
            {
                item.CategoryName = listings.First(x => x.Id == item.Id).Category.Name;
            }
            return View(lastListings);
        }

        public async Task<IActionResult> Listings(int categoryId, string listingType)
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories.Where(x => x.IsActive).Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString(),
                Selected = x.Id == categoryId
            }).ToList();
            ViewBag.ListingType = listingType;
            return View();
        }

        public async Task<IActionResult> GetListings(FilterModel filter)
        {
            var listings = await _listingRepository.GetAllWithCategoryAsync();
            listings = listings.Where(x => x.IsActive).ToList();

            if (filter.CategoryId > 0)
            {
                listings = listings.Where(x => x.CategoryId == filter.CategoryId).ToList();
            }
            if (!string.IsNullOrEmpty(filter.ListingType))
            {
                listings = listings.Where(x => x.ListingType == filter.ListingType).ToList();
            }
            if (!string.IsNullOrEmpty(filter.City))
            {
                var city = filter.City.ToLower();
                listings = listings.Where(x => x.City.ToLower().Contains(city) || x.District.ToLower().Contains(city)).ToList();
            }
            if (filter.MinPrice != null)
            {
                listings = listings.Where(x => x.Price >= filter.MinPrice).ToList();
            }
            if (filter.MaxPrice != null)
            {
                listings = listings.Where(x => x.Price <= filter.MaxPrice).ToList();
            }
            if (filter.MinSquareMeter != null)
            {
                listings = listings.Where(x => x.SquareMeter >= filter.MinSquareMeter).ToList();
            }
            if (filter.MaxSquareMeter != null)
            {
                listings = listings.Where(x => x.SquareMeter <= filter.MaxSquareMeter).ToList();
            }
            if (!string.IsNullOrEmpty(filter.RoomCount))
            {
                listings = listings.Where(x => x.RoomCount == filter.RoomCount).ToList();
            }
            if (filter.MaxBuildingAge != null)
            {
                listings = listings.Where(x => x.BuildingAge <= filter.MaxBuildingAge).ToList();
            }
            if (!string.IsNullOrEmpty(filter.HeatingType))
            {
                listings = listings.Where(x => x.HeatingType == filter.HeatingType).ToList();
            }
            if (!string.IsNullOrEmpty(filter.ParkingType))
            {
                if (filter.ParkingType == "Var")
                {
                    listings = listings.Where(x => x.ParkingType != "Yok").ToList();
                }
                else
                {
                    listings = listings.Where(x => x.ParkingType == filter.ParkingType).ToList();
                }
            }
            if (!string.IsNullOrEmpty(filter.Elevator))
            {
                listings = listings.Where(x => x.HasElevator == (filter.Elevator == "Var")).ToList();
            }
            if (!string.IsNullOrEmpty(filter.Furnished))
            {
                listings = listings.Where(x => x.IsFurnished == (filter.Furnished == "Eşyalı")).ToList();
            }
            if (!string.IsNullOrEmpty(filter.Balcony))
            {
                listings = listings.Where(x => x.HasBalcony == (filter.Balcony == "Var")).ToList();
            }
            if (!string.IsNullOrEmpty(filter.Site))
            {
                listings = listings.Where(x => x.InSite == (filter.Site == "Evet")).ToList();
            }

            if (filter.Sort == "artan")
            {
                listings = listings.OrderBy(x => x.Price).ToList();
            }
            else if (filter.Sort == "azalan")
            {
                listings = listings.OrderByDescending(x => x.Price).ToList();
            }
            else if (filter.Sort == "yeni-bina")
            {
                listings = listings.OrderBy(x => x.BuildingAge).ToList();
            }

            var listingModels = _mapper.Map<List<ListingModel>>(listings);
            foreach (var item in listingModels)
            {
                item.CategoryName = listings.First(x => x.Id == item.Id).Category.Name;
            }
            return Json(listingModels);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var listing = await _listingRepository.GetByIdWithPhotosAsync(id);
            if (listing == null || !listing.IsActive)
            {
                _notyf.Error("İlan Bulunamadı!");
                return RedirectToAction("Index");
            }

            listing.ViewCount = listing.ViewCount + 1;
            await _listingRepository.UpdateAsync(listing);

            var listingModel = _mapper.Map<ListingModel>(listing);
            listingModel.CategoryName = listing.Category.Name;
            listingModel.Photos = _mapper.Map<List<ListingPhotoModel>>(listing.Photos.OrderBy(x => x.Id).ToList());

            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                listingModel.IsFavorite = _favoriteRepository.Where(x => x.UserId == userId && x.ListingId == id).Count() > 0;
                var conversation = _conversationRepository.Where(x => x.UserId == userId && x.ListingId == id).FirstOrDefault();
                ViewBag.ConversationId = conversation != null ? conversation.Id : 0;
            }
            return View(listingModel);
        }

        [HttpPost]
        public async Task<IActionResult> StartConversation(int listingId, string text)
        {
            if (!User.Identity.IsAuthenticated)
            {
                _result.Status = false;
                _result.Message = "Mesaj göndermek için oturum açınız!";
                return Json(_result);
            }
            if (User.IsInRole("Admin"))
            {
                _result.Status = false;
                _result.Message = "Yönetici kendi ilanına mesaj gönderemez!";
                return Json(_result);
            }
            if (string.IsNullOrWhiteSpace(text))
            {
                _result.Status = false;
                _result.Message = "Mesaj yazınız!";
                return Json(_result);
            }

            var listing = await _listingRepository.GetByIdAsync(listingId);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var conversation = _conversationRepository.Where(x => x.UserId == userId && x.ListingId == listingId).FirstOrDefault();
            if (conversation == null)
            {
                conversation = new Conversation();
                conversation.ListingId = listingId;
                conversation.UserId = userId;
                conversation.IsActive = true;
                conversation.Created = DateTime.Now;
                conversation.Updated = DateTime.Now;
                conversation.LastMessageDate = DateTime.Now;
                await _conversationRepository.AddAsync(conversation);
            }

            var message = new Message();
            message.ConversationId = conversation.Id;
            message.SenderId = userId;
            message.Text = text;
            message.FromAgent = false;
            message.IsRead = false;
            message.IsActive = true;
            message.Created = DateTime.Now;
            message.Updated = DateTime.Now;
            await _messageRepository.AddAsync(message);

            conversation.LastMessageDate = DateTime.Now;
            await _conversationRepository.UpdateAsync(conversation);

            await _hubContext.Clients.Group("Admins").SendAsync("NewMessage", conversation.Id, User.FindFirstValue("FullName"), listing.Title, text, message.Created.ToString("HH:mm"));

            _result.Status = true;
            _result.Message = conversation.Id.ToString();
            return Json(_result);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleFavorite(int id)
        {
            if (!User.Identity.IsAuthenticated)
            {
                _result.Status = false;
                _result.Message = "Favorilere eklemek için oturum açınız!";
                return Json(_result);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var favorite = _favoriteRepository.Where(x => x.UserId == userId && x.ListingId == id).FirstOrDefault();
            if (favorite != null)
            {
                await _favoriteRepository.DeleteAsync(favorite.Id);
                _result.Status = true;
                _result.Message = "Favorilerden Çıkarıldı";
                return Json(_result);
            }

            favorite = new Favorite();
            favorite.UserId = userId;
            favorite.ListingId = id;
            favorite.IsActive = true;
            favorite.Created = DateTime.Now;
            favorite.Updated = DateTime.Now;
            await _favoriteRepository.AddAsync(favorite);

            var listing = await _listingRepository.GetByIdAsync(id);
            await _hubContext.Clients.Group("Admins").SendAsync("NewFavorite", User.FindFirstValue("FullName"), listing.Title);

            _result.Status = true;
            _result.Message = "Favorilere Eklendi";
            return Json(_result);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlı Değildir!");
                return View(model);
            }

            var signInResult = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, true);
            if (signInResult.Succeeded)
            {
                _notyf.Success("Hoşgeldiniz " + user.FullName);
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Home");
            }
            if (signInResult.IsLockedOut)
            {
                _notyf.Error("Kullanıcı Girişi " + user.LockoutEnd.Value.LocalDateTime.ToShortTimeString() + " saatine kadar kısıtlanmıştır!");
                return View(model);
            }

            _notyf.Error("Geçersiz Parola! Başarısız Giriş Sayısı : " + await _userManager.GetAccessFailedCountAsync(user) + "/3");
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var photoUrl = "no-img.png";
            if (model.PhotoFile != null)
            {
                var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
                var filename = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoFile.FileName);
                var photoPath = Path.Combine(rootFolder.First(x => x.Name == "userPhotos").PhysicalPath, filename);
                using var stream = new FileStream(photoPath, FileMode.Create);
                model.PhotoFile.CopyTo(stream);
                photoUrl = filename;
            }

            var user = new AppUser { UserName = model.UserName, Email = model.Email, FullName = model.FullName, PhotoUrl = photoUrl, Created = DateTime.Now };
            var identityResult = await _userManager.CreateAsync(user, model.Password);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                    _notyf.Error(item.Description);
                }
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Uye");
            await _hubContext.Clients.Group("Admins").SendAsync("NewUser", user.FullName);

            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız");
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult PageNotFound()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
