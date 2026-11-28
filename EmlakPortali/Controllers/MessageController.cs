using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MessageController : Controller
    {
        private readonly MessageRepository _messageRepository;
        private readonly ListingRepository _listingRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public MessageController(MessageRepository messageRepository, ListingRepository listingRepository, IMapper mapper, INotyfService notyf)
        {
            _messageRepository = messageRepository;
            _listingRepository = listingRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _messageRepository.GetAllWithListingAsync();
            var messageModels = _mapper.Map<List<MessageModel>>(messages);
            foreach (var item in messageModels)
            {
                var listing = messages.First(x => x.Id == item.Id).Listing;
                item.ListingTitle = listing != null ? listing.Title : "-";
            }
            return View(messageModels);
        }

        // mesaj açılınca okundu yapılır
        public async Task<IActionResult> Detail(int id)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            if (!message.IsRead)
            {
                message.IsRead = true;
                await _messageRepository.UpdateAsync(message);
            }
            var messageModel = _mapper.Map<MessageModel>(message);
            if (message.ListingId != null)
            {
                var listing = await _listingRepository.GetByIdAsync(message.ListingId.Value);
                messageModel.ListingTitle = listing != null ? listing.Title : "-";
            }
            return View(messageModel);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            var messageModel = _mapper.Map<MessageModel>(message);
            return View(messageModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(MessageModel model)
        {
            await _messageRepository.DeleteAsync(model.Id);
            _notyf.Success("Mesaj Silindi");
            return RedirectToAction("Index");
        }
    }
}
