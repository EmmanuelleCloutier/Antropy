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

				DrawRect(rect, new Color("#52634A"));
				DrawRect(rect, new Color("#34422E"), false, 3.0f);
			}
		}
	}
}
