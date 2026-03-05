using AutoMapper;
using LinkUp.Application.DTOs.Battleship;
using LinkUp.Web.ViewModels.Battleship;

namespace LinkUp.Web.Mapping;

public class WebMappingProfile : Profile
{
    public WebMappingProfile()
    {
        CreateMap<BattleshipIndexDto, BattleshipIndexVm>();
        CreateMap<BattleshipGameRowDto, BattleshipGameRowVm>();
        CreateMap<BattleshipHistoryRowDto, BattleshipHistoryRowVm>();

        CreateMap<StartGameVm, CreateGameRequestDto>()
            .ForMember(d => d.FriendId, opt => opt.MapFrom(s => s.SelectedFriendUserId));
    }
}