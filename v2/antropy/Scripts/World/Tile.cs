using Godot;

public class Tile
{
	public Vector2I GridPosition { get; }

	public ColonyType Owner { get; private set; }

	public Tile(Vector2I gridPosition)
	{
		GridPosition = gridPosition;
		Owner = ColonyType.None;
	}

	public void SetOwner(ColonyType colony)
	{
		Owner = colony;
	}

	public Color GetColor()
	{
		return Colony.GetColonyColor(Owner);
	}
}
