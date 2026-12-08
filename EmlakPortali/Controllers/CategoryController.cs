using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly ListingRepository _listingRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public CategoryController(CategoryRepository categoryRepository, ListingRepository listingRepository, IMapper mapper, INotyfService notyf)
        {
            _categoryRepository = categoryRepository;
            _listingRepository = listingRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id)
        {
            var result = new ResultModel();
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                result.Status = false;
                result.Message = "Kategori Bulunamadı!";
                return Json(result);
            }
            category.IsActive = !category.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);

            result.Status = category.IsActive;
            result.Message = category.IsActive ? "Kategori Aktif Yapıldı" : "Kategori Pasif Yapıldı";
            return Json(result);
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryRepository.GetAllAsync();
            var categoryModels = _mapper.Map<List<CategoryModel>>(categories);
            foreach (var item in categoryModels)
            {
                item.ListingCount = _listingRepository.Where(x => x.CategoryId == item.Id).Count();
            }
            return View(categoryModels);
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (_categoryRepository.Where(x => x.Name == model.Name).Count() > 0)
            {
                _notyf.Error(model.Name + " adlı kategori kayıtlıdır!");
                return View(model);
            }

            var category = new Category();
            category.Name = model.Name;
            category.IsActive = model.IsActive;
            category.Created = DateTime.Now;
            category.Updated = DateTime.Now;
            await _categoryRepository.AddAsync(category);

            _notyf.Success("Kategori Eklendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            var categoryModel = _mapper.Map<CategoryModel>(category);
            return View(categoryModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(CategoryModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var category = await _categoryRepository.GetByIdAsync(model.Id);
            category.Name = model.Name;
            category.IsActive = model.IsActive;
            category.Updated = DateTime.Now;
            await _categoryRepository.UpdateAsync(category);

            _notyf.Success("Kategori Güncellendi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            var categoryModel = _mapper.Map<CategoryModel>(category);
            return View(categoryModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(CategoryModel model)
        {
            if (_listingRepository.Where(x => x.CategoryId == model.Id).Count() > 0)
            {
                _notyf.Error("Bu kategoride ilan olduğu için silinemez!");
                return RedirectToAction("Index");
            }
            await _categoryRepository.DeleteAsync(model.Id);
            _notyf.Success("Kategori Silindi");
            return RedirectToAction("Index");
        }
    }
}
