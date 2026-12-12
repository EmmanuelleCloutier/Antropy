using Godot;

public class Tile
{
	public Vector2I GridPosition { get; }

	public Tile(Vector2I gridPosition)
	{
		GridPosition = gridPosition;
	}
}
