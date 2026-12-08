using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;

        public UserController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IMapper mapper, INotyfService notyf, IFileProvider fileProvider)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.OrderBy(x => x.UserName).ToList();
            var userModels = new List<UserModel>();
            foreach (var user in users)
            {
                var userModel = _mapper.Map<UserModel>(user);
                userModel.Roles = (await _userManager.GetRolesAsync(user)).ToList();
                userModel.IsLocked = user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.Now;
                userModels.Add(userModel);
            }
            return View(userModels);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var result = new ResultModel();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                result.Status = false;
                result.Message = "Kullanıcı Bulunamadı!";
                return Json(result);
            }
            if (user.UserName == User.Identity.Name)
            {
                result.Status = false;
                result.Message = "Kendi Hesabınızı Kilitleyemezsiniz!";
                return Json(result);
            }

            var isLocked = user.LockoutEnd != null && user.LockoutEnd > DateTimeOffset.Now;
            if (isLocked)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
                result.Status = false;
                result.Message = "Kullanıcının Kilidi Açıldı";
            }
            else
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
                await _userManager.UpdateSecurityStampAsync(user);
                result.Status = true;
                result.Message = "Kullanıcı Kilitlendi";
            }
            return Json(result);
        }

        public IActionResult Add()
        {
            ViewBag.Roles = _roleManager.Roles.Select(x => x.Name).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(RegisterModel model)
        {
            ViewBag.Roles = _roleManager.Roles.Select(x => x.Name).ToList();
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

            await _userManager.AddToRoleAsync(user, string.IsNullOrEmpty(model.Role) ? "Uye" : model.Role);

            _notyf.Success("Kullanıcı Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            userModel.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            ViewBag.Roles = _roleManager.Roles.Select(x => x.Name).ToList();
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            ViewBag.Roles = _roleManager.Roles.Select(x => x.Name).ToList();
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            var oldRoles = await _userManager.GetRolesAsync(user);
            var newRoles = model.Roles ?? new List<string>();

            if (oldRoles.Contains("Admin") && !newRoles.Contains("Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count < 2)
                {
                    _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                    return View(model);
                }
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    _notyf.Error(item.Description);
                }
                return View(model);
            }

            await _userManager.RemoveFromRolesAsync(user, oldRoles.Except(newRoles));
            await _userManager.AddToRolesAsync(user, newRoles.Except(oldRoles));

            _notyf.Success("Kullanıcı Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            var userModel = _mapper.Map<UserModel>(user);
            userModel.Roles = (await _userManager.GetRolesAsync(user)).ToList();
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count < 2)
                {
                    _notyf.Error("Sistemde En Az Bir Adet Yönetici Üye Olması Gerekir!");
                    return RedirectToAction("Index");
                }
            }

            await _userManager.DeleteAsync(user);
            _notyf.Success("Kullanıcı Silindi");
            return RedirectToAction("Index");
        }
    }
}
