using Godot;
using System.Collections.Generic;

public partial class ColonyManager : Node2D
{
	private readonly Dictionary<ColonyType, Colony> _colonies = new();

	public override void _Ready()
	{
		InitializeColonies();
		TestColonyManager();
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
	
	private void TestColonyManager()
	{
		GD.Print("=== COLONY MANAGER TESTS ===");

		GD.Print($"Gray exists: {HasColony(ColonyType.Gray)}");
		GD.Print($"Yellow exists: {HasColony(ColonyType.Yellow)}");
		GD.Print($"Red exists: {HasColony(ColonyType.Red)}");
		GD.Print($"None exists: {HasColony(ColonyType.None)}");

		Colony red = GetColony(ColonyType.Red);

		GD.Print($"Retrieved colony: {red?.Name}");

		CreateColony(ColonyType.Red);
		CreateColony(ColonyType.None);

		GD.Print($"Final colony count: {GetColonyCount()}");

		GD.Print($"Invalid colony is null: {GetColony(ColonyType.None) == null}");
	}
}
