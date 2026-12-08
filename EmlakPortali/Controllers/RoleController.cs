using AspNetCoreHero.ToastNotification.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly INotyfService _notyf;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager, INotyfService notyf)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var roles = _roleManager.Roles.OrderBy(x => x.Name).ToList();
            var roleModels = new List<RoleModel>();
            foreach (var role in roles)
            {
                var users = await _userManager.GetUsersInRoleAsync(role.Name);
                roleModels.Add(new RoleModel { Id = role.Id, Name = role.Name, UserCount = users.Count });
            }
            return View(roleModels);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var identityResult = await _roleManager.CreateAsync(new AppRole { Name = model.Name });
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    _notyf.Error(item.Description);
                }
                return View(model);
            }
            _notyf.Success("Rol Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role.Name == "Admin" || role.Name == "Uye")
            {
                _notyf.Error("Sistem Rolleri Değiştirilemez!");
                return RedirectToAction("Index");
            }
            return View(new RoleModel { Id = role.Id, Name = role.Name });
        }

        [HttpPost]
        public async Task<IActionResult> Update(RoleModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var role = await _roleManager.FindByIdAsync(model.Id);
            role.Name = model.Name;
            var identityResult = await _roleManager.UpdateAsync(role);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    _notyf.Error(item.Description);
                }
                return View(model);
            }
            _notyf.Success("Rol Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role.Name == "Admin" || role.Name == "Uye")
            {
                _notyf.Error("Sistem Rolleri Silinemez!");
                return RedirectToAction("Index");
            }
            var users = await _userManager.GetUsersInRoleAsync(role.Name);
            return View(new RoleModel { Id = role.Id, Name = role.Name, UserCount = users.Count });
        }

        [HttpPost]
        public async Task<IActionResult> Delete(RoleModel model)
        {
            var role = await _roleManager.FindByIdAsync(model.Id);
            await _roleManager.DeleteAsync(role);
            _notyf.Success("Rol Silindi");
            return RedirectToAction("Index");
        }
    }
}
