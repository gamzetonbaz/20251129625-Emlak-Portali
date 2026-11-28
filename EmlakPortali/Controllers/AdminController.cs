using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmlakPortali.Repositories;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly UserRepository _userRepository;
        private readonly MessageRepository _messageRepository;

        public AdminController(ListingRepository listingRepository, CategoryRepository categoryRepository, UserRepository userRepository, MessageRepository messageRepository)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
            _messageRepository = messageRepository;
        }

        public async Task<IActionResult> Index()
        {
            var listings = await _listingRepository.GetAllAsync();
            var messages = await _messageRepository.GetAllWithListingAsync();

            ViewBag.ListingCount = listings.Count;
            ViewBag.ActiveListingCount = listings.Count(x => x.IsActive);
            ViewBag.CategoryCount = (await _categoryRepository.GetAllAsync()).Count;
            ViewBag.UserCount = (await _userRepository.GetAllAsync()).Count;
            ViewBag.UnreadMessageCount = messages.Count(x => !x.IsRead);
            ViewBag.LastMessages = messages.Take(5).ToList();
            ViewBag.MostViewed = listings.OrderByDescending(x => x.ViewCount).Take(5).ToList();

            return View();
        }
    }
}
