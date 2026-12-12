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
		return Owner switch
		{
			ColonyType.Gray => new Color("#969CA3"),
			ColonyType.Yellow => new Color("#E8C34A"),
			ColonyType.Red => new Color("#CB5151"),
			_ => new Color("#52634A")
		};
	}
}
