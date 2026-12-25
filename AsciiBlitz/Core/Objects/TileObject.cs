using AsciiBlitz.Core.Types;

namespace AsciiBlitz.Core.Objects;

public abstract class TileObject : GameObject {
  public Vec2Int Pos { get; private set; } = Vec2Int.Zero;

  /// <summary>
  /// True when units cannot see through this tile.
  /// </summary>
  public virtual bool BlocksVision => false;

  public void SetPos(Vec2Int pos) {
    Pos = pos;
  }

  public virtual bool CollidesWith(GameObject obj) {
    return true;
  }
}
