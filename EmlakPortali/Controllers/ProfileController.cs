using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.FileProviders;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ConversationRepository _conversationRepository;
        private readonly MessageRepository _messageRepository;
        private readonly FavoriteRepository _favoriteRepository;
        private readonly IHubContext<EmlakHub> _hubContext;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        ResultModel _result = new ResultModel();

        public ProfileController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, ConversationRepository conversationRepository, MessageRepository messageRepository, FavoriteRepository favoriteRepository, IHubContext<EmlakHub> hubContext, IMapper mapper, INotyfService notyf, IFileProvider fileProvider)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _conversationRepository = conversationRepository;
            _hubContext = hubContext;
            _messageRepository = messageRepository;
            _favoriteRepository = favoriteRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var profileModel = _mapper.Map<ProfileModel>(user);
            return View(profileModel);
        }

        [HttpPost]
        public async Task<IActionResult> Index(ProfileModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (!ModelState.IsValid)
            {
                model.UserName = user.UserName;
                model.PhotoUrl = user.PhotoUrl;
                return View(model);
            }

            if (model.PhotoFile != null)
            {
                var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
                var filename = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoFile.FileName);
                var photoPath = Path.Combine(rootFolder.First(x => x.Name == "userPhotos").PhysicalPath, filename);
                using var stream = new FileStream(photoPath, FileMode.Create);
                model.PhotoFile.CopyTo(stream);
                user.PhotoUrl = filename;
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    _notyf.Error(item.Description);
                }
                model.UserName = user.UserName;
                model.PhotoUrl = user.PhotoUrl;
                return View(model);
            }

            await _signInManager.RefreshSignInAsync(user);
            _notyf.Success("Bilgileriniz Güncellendi");
            return RedirectToAction("Index");
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userManager.GetUserAsync(User);
            var identityResult = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    _notyf.Error(item.Description);
                }
                return View(model);
            }
            await _signInManager.RefreshSignInAsync(user);
            _notyf.Success("Parolanız Değiştirildi");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Messages()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var conversations = await _conversationRepository.GetByUserIdAsync(userId);
            var conversationModels = conversations.Select(x => ConversationModel.Create(x, false)).ToList();
            return View(conversationModels);
        }

        public async Task<IActionResult> Chat(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var conversation = await _conversationRepository.GetWithMessagesAsync(id);
            if (conversation == null || conversation.UserId != userId)
            {
                _notyf.Error("Mesajlaşma Bulunamadı!");
                return RedirectToAction("Messages");
            }

            foreach (var item in conversation.Messages.Where(x => x.FromAgent && !x.IsRead))
            {
                item.IsRead = true;
                await _messageRepository.UpdateAsync(item);
            }

            var conversationModel = ConversationModel.Create(conversation, false);
            conversationModel.Messages = _mapper.Map<List<MessageModel>>(conversation.Messages.OrderBy(x => x.Id).ToList());
            return View(conversationModel);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(int conversationId, string text)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var conversation = await _conversationRepository.GetWithMessagesAsync(conversationId);
            if (conversation == null || conversation.UserId != userId)
            {
                _result.Status = false;
                _result.Message = "Mesajlaşma Bulunamadı!";
                return Json(_result);
            }
            if (string.IsNullOrWhiteSpace(text))
            {
                _result.Status = false;
                _result.Message = "Mesaj yazınız!";
                return Json(_result);
            }

            var message = new Message();
            message.ConversationId = conversationId;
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

            await _hubContext.Clients.Group("Admins").SendAsync("NewMessage", conversationId, User.FindFirstValue("FullName"), conversation.Listing.Title, text, message.Created.ToString("HH:mm"));

            _result.Status = true;
            _result.Message = message.Created.ToString("HH:mm");
            return Json(_result);
        }

        [HttpPost]
        public async Task<IActionResult> MarkRead(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var conversation = await _conversationRepository.GetByIdAsync(id);
            if (conversation == null || conversation.UserId != userId)
            {
                return Json(false);
            }
            var messages = _messageRepository.Where(x => x.ConversationId == id && x.FromAgent && !x.IsRead).ToList();
            foreach (var item in messages)
            {
                item.IsRead = true;
                await _messageRepository.UpdateAsync(item);
            }
            return Json(true);
        }

        public IActionResult UnreadCount()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var conversationIds = _conversationRepository.Where(x => x.UserId == userId).Select(x => x.Id).ToList();
            var count = _messageRepository.Where(x => conversationIds.Contains(x.ConversationId) && x.FromAgent && !x.IsRead).Count();
            return Json(count);
        }

        public async Task<IActionResult> Favorites()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var favorites = await _favoriteRepository.GetByUserIdAsync(userId);
            var listingModels = new List<ListingModel>();
            foreach (var item in favorites)
            {
                var listingModel = _mapper.Map<ListingModel>(item.Listing);
                listingModel.CategoryName = item.Listing.Category.Name;
                listingModels.Add(listingModel);
            }
            return View(listingModels);
        }
    }
}
