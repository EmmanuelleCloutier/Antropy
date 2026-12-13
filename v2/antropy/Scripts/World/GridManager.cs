using Godot;

public partial class GridManager : Node2D
{
	[Export] public int GridWidth = 50;
	[Export] public int GridHeight = 50;
	[Export] public int TileSize = 32;

	private Tile[,] _tiles;

	public override void _Ready()
	{
		GenerateGrid();
		//TestColony();
		//TestGrid();
		//TestTileOwnership();
	}

	public void GenerateGrid()
	{
		_tiles = new Tile[GridWidth, GridHeight];

		for (int x = 0; x < GridWidth; x++)
		{
			for (int y = 0; y < GridHeight; y++)
			{
				_tiles[x, y] = new Tile(
					new Vector2I(x, y)
				);
			}
		}

		QueueRedraw();

		GD.Print($"Grid generated: {GridWidth * GridHeight} tiles.");
	}

	public override void _Draw()
	{
		if (_tiles == null)
			return;

		for (int x = 0; x < GridWidth; x++)
		{
			for (int y = 0; y < GridHeight; y++)
			{
				Vector2 position = new Vector2(
					x * TileSize,
					y * TileSize
				);

				Rect2 rect = new Rect2(
					position,
					new Vector2(TileSize, TileSize)
				);

				DrawRect(rect, _tiles[x, y].GetColor());
				DrawRect(rect, new Color("#34422E"), false, 3.0f);
			}
		}
	}
	
	public bool IsValidPosition(Vector2I gridPosition)
	{
		return gridPosition.X >= 0 &&
			   gridPosition.X < GridWidth &&
			   gridPosition.Y >= 0 &&
			   gridPosition.Y < GridHeight;
	}
	
	public Tile GetTile(Vector2I gridPosition)
	{
		if (_tiles == null || !IsValidPosition(gridPosition))
			return null;

		return _tiles[gridPosition.X, gridPosition.Y];
	}
	
	public Vector2I WorldToGrid(Vector2 worldPosition)
	{
		Vector2 localPosition = ToLocal(worldPosition);

		return new Vector2I(
			Mathf.FloorToInt(localPosition.X / TileSize),
			Mathf.FloorToInt(localPosition.Y / TileSize)
		);
	}
	
	public Vector2 GridToWorld(Vector2I gridPosition)
	{
		Vector2 localPosition = new Vector2(
			gridPosition.X * TileSize + TileSize / 2.0f,
			gridPosition.Y * TileSize + TileSize / 2.0f
		);

		return ToGlobal(localPosition);
	}
	
	private void TestGrid()
	{
		GD.Print("=== GRID TESTS ===");

		GD.Print($"Valid position: {IsValidPosition(new Vector2I(10, 10))}");

		GD.Print($"Invalid position: {IsValidPosition(new Vector2I(50, 50))}");

		GD.Print($"Negative position: {IsValidPosition(new Vector2I(-1, 0))}");

		GD.Print($"WorldToGrid: {WorldToGrid(new Vector2(80, 48))}");

		GD.Print($"GridToWorld: {GridToWorld(new Vector2I(2, 1))}");

		Tile tile = GetTile(new Vector2I(5, 5));

		GD.Print($"GetTile: {tile?.GridPosition}");

		GD.Print($"Invalid tile is null: {GetTile(new Vector2I(50, 50)) == null}");
	}
	
	public void SetTileOwnership(
	Vector2I gridPosition,
	ColonyType colony)
	{
		Tile tile = GetTile(gridPosition);

		if (tile == null)
			return;

		if (tile.Owner == colony)
			return;

		tile.SetOwner(colony);

		QueueRedraw();
	}
	
	private void TestTileOwnership()
	{
		SetTileOwnership(new Vector2I(10, 10), ColonyType.Gray);
		SetTileOwnership(new Vector2I(11, 10), ColonyType.Gray);
		SetTileOwnership(new Vector2I(12, 10), ColonyType.Gray);

		SetTileOwnership(new Vector2I(25, 25), ColonyType.Yellow);
		SetTileOwnership(new Vector2I(26, 25), ColonyType.Yellow);
		SetTileOwnership(new Vector2I(27, 25), ColonyType.Yellow);

		SetTileOwnership(new Vector2I(40, 40), ColonyType.Red);
		SetTileOwnership(new Vector2I(41, 40), ColonyType.Red);
		SetTileOwnership(new Vector2I(42, 40), ColonyType.Red);
	}
	
	public void UpdateTileFromWorldPosition(
	Vector2 worldPosition,
	ColonyType colony)
	{
		Vector2I gridPosition = WorldToGrid(worldPosition);

		SetTileOwnership(gridPosition, colony);
	}
	
	private void TestColony()
	{
		Colony colony = new Colony(ColonyType.Red);

		GD.Print("=== COLONY TESTS ===");

		GD.Print($"Name: {colony.Name}");
		GD.Print($"Type: {colony.Type}");
		GD.Print($"Initial population: {colony.AntCount}");

		colony.RegisterAnt();
		colony.RegisterAnt();
		colony.RegisterAnt();

		GD.Print($"Population after spawning: {colony.AntCount}");

		colony.UnregisterAnt();

		GD.Print($"Population after removal: {colony.AntCount}");

		colony.UnregisterAnt();
		colony.UnregisterAnt();
		colony.UnregisterAnt();

		GD.Print($"Minimum population: {colony.AntCount}");
	}
		
}
