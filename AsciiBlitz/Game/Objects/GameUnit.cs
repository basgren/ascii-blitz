using AsciiBlitz.Core.Objects;

namespace AsciiBlitz.Game.Objects;

/// <summary>
/// A unit that has access to the state of the game, for example to spawn other units.
/// </summary>
public abstract class GameUnit : UnitObject {
  private IGameState? _gameState;

  public IGameState GameState {
    get => _gameState ?? throw new NullReferenceException($"Game state is not set for object {this}");
    set => _gameState = value;
  }
}
