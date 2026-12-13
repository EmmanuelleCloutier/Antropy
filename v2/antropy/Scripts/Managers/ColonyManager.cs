using Godot;
using System.Collections.Generic;

public partial class ColonyManager : Node2D
{
	private readonly Dictionary<ColonyType, Colony> _colonies = new();

	[Export] public GridManager Grid;

	[Export] public Vector2I GrayNestPosition = new Vector2I(8, 8);

	[Export] public Vector2I YellowNestPosition = new Vector2I(41, 8);

	[Export] public Vector2I RedNestPosition = new Vector2I(25, 41);

	public override void _Ready()
	{
		if (Grid == null)
		{
			GD.PushError("GridManager reference is missing.");
			return;
		}

		InitializeColonies();

		InitializeNests();
	}
	private void InitializeColonies()
	{
		_colonies.Clear();

		CreateColony(ColonyType.Gray);
		CreateColony(ColonyType.Yellow);
		CreateColony(ColonyType.Red);

		GD.Print($"Total colonies: {_colonies.Count}");
	}

	public void CreateColony(ColonyType type)
	{
		if (type == ColonyType.None)
			return;

		if (_colonies.ContainsKey(type))
			return;

		Colony colony = new Colony(type);

		_colonies.Add(type, colony);

		GD.Print($"Colony created: {colony.Name}");
	}

	public Colony GetColony(ColonyType type)
	{
		return _colonies.TryGetValue(type, out Colony colony)
			? colony
			: null;
	}

	public bool HasColony(ColonyType type)
	{
		return _colonies.ContainsKey(type);
	}

	public int GetColonyCount()
	{
		return _colonies.Count;
	}

	public IReadOnlyDictionary<ColonyType, Colony> GetAllColonies()
	{
		return _colonies;
	}
	
	private void InitializeNests()
	{
		CreateNest(ColonyType.Gray, GrayNestPosition);
		CreateNest(ColonyType.Yellow, YellowNestPosition);
		CreateNest(ColonyType.Red, RedNestPosition);
	}

	private void CreateNest(
		ColonyType type,
		Vector2I gridPosition)
	{
		Colony colony = GetColony(type);

		if (colony == null || colony.ColonyNest != null)
			return;

		if (!Grid.IsValidPosition(gridPosition))
		{
			GD.PushError($"Invalid nest position: {gridPosition}");
			return;
		}

		Nest nest = new Nest();

		nest.Name = $"{type}Nest";

		AddChild(nest);

		nest.Initialize(colony, gridPosition, Grid);

		colony.AssignNest(nest);

		GD.Print($"Nest created: {nest.Name} at {gridPosition}");
	}
	
	
}
