using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ListingRepository _listingRepository;
        private readonly CategoryRepository _categoryRepository;
        private readonly ConversationRepository _conversationRepository;
        private readonly MessageRepository _messageRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly UserManager<AppUser> _userManager;

        public AdminController(ListingRepository listingRepository, CategoryRepository categoryRepository, ConversationRepository conversationRepository, MessageRepository messageRepository, FavoriteRepository favoriteRepository, UserManager<AppUser> userManager)
        {
            _listingRepository = listingRepository;
            _categoryRepository = categoryRepository;
            _conversationRepository = conversationRepository;
            _messageRepository = messageRepository;
            _favoriteRepository = favoriteRepository;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var listings = await _listingRepository.GetAllAsync();
            var conversations = await _conversationRepository.GetAllWithDetailsAsync();

            ViewBag.ListingCount = listings.Count;
            ViewBag.ActiveListingCount = listings.Count(x => x.IsActive);
            ViewBag.CategoryCount = (await _categoryRepository.GetAllAsync()).Count;
            ViewBag.UserCount = _userManager.Users.Count();
            ViewBag.UnreadMessageCount = _messageRepository.Where(x => !x.FromAgent && !x.IsRead).Count();
            ViewBag.FavoriteCount = (await _favoriteRepository.GetAllAsync()).Count;
            ViewBag.LastConversations = conversations.Take(5).Select(x => ConversationModel.Create(x, true)).ToList();
            ViewBag.MostViewed = listings.OrderByDescending(x => x.ViewCount).Take(5).ToList();

            return View();
        }

        public IActionResult GetUnreadCount()
        {
            return Json(_messageRepository.Where(x => !x.FromAgent && !x.IsRead).Count());
        }
    }
}
