using AsciiBlitz.Core.Types;

namespace AsciiBlitz.Core.Objects;

public abstract class UnitObject : GameObject {
  public Vec2 Pos;
  public Vec2 Size { get; protected init; } = new(1f, 1f); // 1x1 grid cell.
  public RectFloat Bounds => new(Pos.X, Pos.Y, Size.X, Size.Y);
  public Direction Dir = Direction.Right;
  public virtual bool BlocksMovement => true;
}
