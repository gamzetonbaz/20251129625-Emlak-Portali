using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using NETCore.Encrypt.Extensions;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly IConfiguration _config;

        public UserController(UserRepository userRepository, IMapper mapper, INotyfService notyf, IFileProvider fileProvider, IConfiguration config)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _config = config;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            var userModels = _mapper.Map<List<UserModel>>(users);
            return View(userModels);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(RegisterModel model)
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

            _notyf.Success("Üye Kaydı Yapılmıştır.");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);

            if (model.Role == "Uye" && user.Role == "Admin")
            {
                if (_userRepository.Where(s => s.Role == "Admin").Count() < 2)
                {
                    _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                    return View(model);
                }
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Role = model.Role;
            user.Updated = DateTime.Now;
            await _userRepository.UpdateAsync(user);

            _notyf.Success("Kullanıcı Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);

            if (user.Role == "Admin")
            {
                if (_userRepository.Where(s => s.Role == "Admin").Count() < 2)
                {
                    _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                    return RedirectToAction("Index");
                }
            }

            await _userRepository.DeleteAsync(model.Id);
            _notyf.Success("Kullanıcı Silindi");
            return RedirectToAction("Index");
        }

        public string MD5Hash(string pass)
        {
            var salt = _config.GetValue<string>("AppSettings:MD5Salt");
            var password = pass + salt;
            var hashed = password.MD5();
            return hashed;
        }
    }
}
