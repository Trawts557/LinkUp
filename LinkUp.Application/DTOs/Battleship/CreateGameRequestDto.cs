
namespace LinkUp.Application.DTOs.Battleship
{
    public class CreateGameRequestDto
    {
        public string PlayerId { get; set; } = string.Empty;
        public string FriendId { get; set; } = string.Empty;
    }
}
