using Godot;

public partial class TestAnt : Node2D
{
	[Export] public GridManager Grid;
	[Export] public ColonyType Colony = ColonyType.Red;
	[Export] public Vector2I StartPosition = new Vector2I(5, 5);
	[Export] public float MoveInterval = 0.15f;

	private Vector2I _currentTile;
	private float _elapsedTime;

	public override void _Ready()
	{
		if (Grid == null)
		{
			GD.PushError("GridManager is missing.");
			SetProcess(false);
			return;
		}

		_currentTile = StartPosition;
	}

	public override void _Process(double delta)
	{
		_elapsedTime += (float)delta;

		if (_elapsedTime < MoveInterval)
			return;

		_elapsedTime = 0;

		MoveAnt();
	}

	private void MoveAnt()
	{
		if (!Grid.IsValidPosition(_currentTile))
		{
			SetProcess(false);
			return;
		}

		GlobalPosition = Grid.GridToWorld(_currentTile);

		Grid.UpdateTileFromWorldPosition(
			GlobalPosition,
			Colony
		);

		_currentTile += Vector2I.Right;
	}

	public override void _Draw()
	{
		DrawCircle(Vector2.Zero, 10.0f, Colors.Black);
		DrawCircle(new Vector2(6, 0), 5.0f, Colors.Black);
	}
}
