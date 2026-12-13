using Godot;

public partial class Nest : Node2D
{
	public Colony OwnerColony { get; private set; }

	public Vector2I GridPosition { get; private set; }

	public void Initialize(
		Colony colony,
		Vector2I gridPosition,
		GridManager grid)
	{
		OwnerColony = colony;
		GridPosition = gridPosition;

		GlobalPosition = grid.GridToWorld(gridPosition);

		grid.SetTileOwnership(gridPosition, colony.Type);

		QueueRedraw();
	}

	public override void _Draw()
	{
		if (OwnerColony == null)
			return;

		DrawCircle(
			Vector2.Zero,
			28.0f,
			OwnerColony.ColonyColor
		);

		DrawCircle(
			Vector2.Zero,
			20.0f,
			new Color("#654321")
		);

		DrawCircle(
			Vector2.Zero,
			12.0f,
			new Color("#252525")
		);
	}
}
