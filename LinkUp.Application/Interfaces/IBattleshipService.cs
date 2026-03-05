using LinkUp.Application.DTOs.Battleship;

namespace LinkUp.Application.Interfaces;

public interface IBattleshipService
{
    Task<BattleshipIndexDto> GetIndexAsync(string userId);
    Task<CreateGameResultDto> CreateGameAsync(CreateGameRequestDto dto);

    Task<PlacementStateDto> GetPlacementStateAsync(int gameId, string userId);
    Task PlaceShipAsync(PlaceShipRequestDto dto);

    Task<AttackStateDto> GetAttackStateAsync(int gameId, string userId);
    Task AttackAsync(AttackRequestDto dto);

    Task<MyBoardDto> GetMyBoardAsync(int gameId, string userId);
    Task SurrenderAsync(int gameId, string userId);
}