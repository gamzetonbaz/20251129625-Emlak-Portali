using AutoMapper;
using EmlakPortali.Models;
using EmlakPortali.ViewModels;

namespace EmlakPortali.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Listing, ListingModel>().ReverseMap();
            CreateMap<ListingPhoto, ListingPhotoModel>().ReverseMap();
            CreateMap<Category, CategoryModel>().ReverseMap();
            CreateMap<Appointment, AppointmentModel>().ReverseMap();
            CreateMap<Message, MessageModel>().ForMember(x => x.SenderName, opt => opt.MapFrom(s => s.Sender != null ? s.Sender.FullName : ""));
            CreateMap<AppUser, UserModel>().ForMember(x => x.Roles, opt => opt.Ignore());
            CreateMap<AppUser, ProfileModel>();
        }
    }
}
