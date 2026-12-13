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
	
	public void UpdateTileFromWorldPosition(
	Vector2 worldPosition,
	ColonyType colony)
	{
		Vector2I gridPosition = WorldToGrid(worldPosition);

		SetTileOwnership(gridPosition, colony);
	}
	
	
		
}
