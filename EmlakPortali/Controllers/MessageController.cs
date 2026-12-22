using System.Security.Claims;
using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using EmlakPortali.Hubs;
using EmlakPortali.Models;
using EmlakPortali.Repositories;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MessageController : Controller
    {
        private readonly ConversationRepository _conversationRepository;
        private readonly MessageRepository _messageRepository;
        private readonly IHubContext<EmlakHub> _hubContext;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        ResultModel _result = new ResultModel();

        public MessageController(ConversationRepository conversationRepository, MessageRepository messageRepository, IHubContext<EmlakHub> hubContext, IMapper mapper, INotyfService notyf)
        {
            _conversationRepository = conversationRepository;
            _messageRepository = messageRepository;
            _hubContext = hubContext;
            _mapper = mapper;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            var conversations = await _conversationRepository.GetAllWithDetailsAsync();
            var conversationModels = conversations.Select(x => ConversationModel.Create(x, true)).ToList();
            return View(conversationModels);
        }

        public async Task<IActionResult> Chat(int id)
        {
            var conversation = await _conversationRepository.GetWithMessagesAsync(id);
            if (conversation == null)
            {
                _notyf.Error("Mesajlaşma Bulunamadı!");
                return RedirectToAction("Index");
            }

            foreach (var item in conversation.Messages.Where(x => !x.FromAgent && !x.IsRead))
            {
                item.IsRead = true;
                await _messageRepository.UpdateAsync(item);
            }

            var conversationModel = ConversationModel.Create(conversation, true);
            conversationModel.Messages = _mapper.Map<List<MessageModel>>(conversation.Messages.OrderBy(x => x.Id).ToList());
            return View(conversationModel);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(int conversationId, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                _result.Status = false;
                _result.Message = "Mesaj yazınız!";
                return Json(_result);
            }

            var conversation = await _conversationRepository.GetByIdAsync(conversationId);
            if (conversation == null)
            {
                _result.Status = false;
                _result.Message = "Mesajlaşma Bulunamadı!";
                return Json(_result);
            }
            var message = new Message();
            message.ConversationId = conversationId;
            message.SenderId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            message.Text = text;
            message.FromAgent = true;
            message.IsRead = false;
            message.IsActive = true;
            message.Created = DateTime.Now;
            message.Updated = DateTime.Now;
            await _messageRepository.AddAsync(message);

            conversation.LastMessageDate = DateTime.Now;
            await _conversationRepository.UpdateAsync(conversation);

            await _hubContext.Clients.User(conversation.UserId).SendAsync("ReceiveMessage", conversationId, text, message.Created.ToString("HH:mm"));

            _result.Status = true;
            _result.Message = message.Created.ToString("HH:mm");
            return Json(_result);
        }

        [HttpPost]
        public async Task<IActionResult> MarkRead(int id)
        {
            var messages = _messageRepository.Where(x => x.ConversationId == id && !x.FromAgent && !x.IsRead).ToList();
            foreach (var item in messages)
            {
                item.IsRead = true;
                await _messageRepository.UpdateAsync(item);
            }
            return Json(true);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var conversation = await _conversationRepository.GetWithMessagesAsync(id);
            if (conversation == null)
            {
                _notyf.Error("Mesajlaşma Bulunamadı!");
                return RedirectToAction("Index");
            }
            var conversationModel = ConversationModel.Create(conversation, true);
            return View(conversationModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ConversationModel model)
        {
            await _conversationRepository.DeleteAsync(model.Id);
            _notyf.Success("Mesajlaşma Silindi");
            return RedirectToAction("Index");
        }
    }
}
