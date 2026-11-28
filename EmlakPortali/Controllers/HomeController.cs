using System.Diagnostics;
using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.FileProviders;
using NETCore.Encrypt.Extensions;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _config;
        private readonly UserRepository _userRepository;
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly MessageRepository _messageRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        ResultModel _result = new ResultModel();

        public HomeController(IConfiguration config, UserRepository userRepository, ListingRepository listingRepository, CategoryRepository categoryRepository, MessageRepository messageRepository, IMapper mapper, INotyfService notyf, IFileProvider fileProvider)
        {
            _config = config;
            _userRepository = userRepository;
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _messageRepository = messageRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        // Ana sayfa - kategoriler ve son eklenen ilanlar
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

            var lastListings = _mapper.Map<List<ListingModel>>(listings.Take(3).ToList());
            foreach (var item in lastListings)
            {
                item.CategoryName = listings.First(x => x.Id == item.Id).Category.Name;
            }
            return View(lastListings);
        }

        // İlanlar sayfası - ilanlar AJAX ile yükleniyor
        public async Task<IActionResult> Listings(int categoryId)
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = categories.Where(x => x.IsActive).Select(x => new SelectListItem
            {
                Text = x.Name,
                Value = x.Id.ToString(),
                Selected = x.Id == categoryId
            }).ToList();
            return View();
        }

        // AJAX: kategori ve ilan tipine göre ilanları getirir
        public async Task<IActionResult> GetListings(int categoryId, string listingType)
        {
            var listings = await _listingRepository.GetAllWithCategoryAsync();
            listings = listings.Where(x => x.IsActive).ToList();

            if (categoryId > 0)
            {
                listings = listings.Where(x => x.CategoryId == categoryId).ToList();
            }
            if (!string.IsNullOrEmpty(listingType))
            {
                listings = listings.Where(x => x.ListingType == listingType).ToList();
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
            var listing = await _listingRepository.GetByIdAsync(id);
            if (listing == null || !listing.IsActive)
            {
                _notyf.Error("İlan Bulunamadı!");
                return RedirectToAction("Index");
            }

            listing.ViewCount = listing.ViewCount + 1;
            await _listingRepository.UpdateAsync(listing);

            var listingModel = _mapper.Map<ListingModel>(listing);
            var category = await _categoryRepository.GetByIdAsync(listing.CategoryId);
            listingModel.CategoryName = category.Name;
            return View(listingModel);
        }

        // AJAX: ilan detay sayfasından mesaj gönderme
        [HttpPost]
        public async Task<IActionResult> SendMessage(MessageModel model)
        {
            if (string.IsNullOrEmpty(model.FullName) || string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Text))
            {
                _result.Status = false;
                _result.Message = "Ad Soyad, E-Posta ve Mesaj alanları zorunludur!";
                return Json(_result);
            }

            var message = new Message();
            message.FullName = model.FullName;
            message.Email = model.Email;
            message.Phone = model.Phone;
            message.Text = model.Text;
            message.ListingId = model.ListingId;
            message.IsRead = false;
            message.IsActive = true;
            message.Created = DateTime.Now;
            message.Updated = DateTime.Now;
            await _messageRepository.AddAsync(message);

            _result.Status = true;
            _result.Message = "Mesajınız İlan Sahibine İletildi.";
            return Json(_result);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var hashedpass = MD5Hash(model.Password);
            var user = _userRepository.Where(s => s.UserName == model.UserName && s.Password == hashedpass).SingleOrDefault();

            if (user == null)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }

            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserName", user.UserName),
                new Claim("PhotoUrl", user.PhotoUrl),
                new Claim("Email", user.Email),
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            AuthenticationProperties properties = new AuthenticationProperties()
            {
                AllowRefresh = true,
                IsPersistent = model.KeepMe
            };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);

            _notyf.Success("Hoşgeldiniz " + user.FullName);

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }
            return RedirectToAction("Index", "Home");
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
            if (_userRepository.Where(s => s.UserName == model.UserName).Count() > 0)
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }
            if (_userRepository.Where(s => s.Email == model.Email).Count() > 0)
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
            var photoUrl = "no-img.png";
            if (model.PhotoFile != null)
            {
                var filename = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoFile.FileName);
                var photoPath = Path.Combine(rootFolder.First(x => x.Name == "userPhotos").PhysicalPath, filename);
                using var stream = new FileStream(photoPath, FileMode.Create);
                model.PhotoFile.CopyTo(stream);
                photoUrl = filename;
            }

            var user = new User();
            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Password = MD5Hash(model.Password);
            user.Email = model.Email;
            user.PhotoUrl = photoUrl;
            user.Role = "Uye";
            user.IsActive = true;
            user.Created = DateTime.Now;
            user.Updated = DateTime.Now;
            await _userRepository.AddAsync(user);

            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız");
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public string MD5Hash(string pass)
        {
            var salt = _config.GetValue<string>("AppSettings:MD5Salt");
            var password = pass + salt;
            var hashed = password.MD5();
            return hashed;
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
