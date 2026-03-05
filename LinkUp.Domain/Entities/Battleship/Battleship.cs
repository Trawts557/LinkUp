namespace LinkUp.Domain.Entities.Battleship;

public enum GameStatus { Active = 1, Finished = 2 }
public enum GamePhase { Placement = 1, Attack = 2 }
public enum AttackResult { Miss = 0, Hit = 1 }