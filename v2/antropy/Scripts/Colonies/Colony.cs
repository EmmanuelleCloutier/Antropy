using Godot;

public class Colony
{
	public ColonyType Type { get; }

	public string Name { get; }

	public Color ColonyColor { get; }

	public int AntCount { get; private set; }
	
	public Nest ColonyNest { get; private set; }

	public Colony(ColonyType type)
	{
		Type = type;
		Name = $"{type} Colony";
		ColonyColor = GetColonyColor(type);
		AntCount = 0;
	}

	public void RegisterAnt()
	{
		AntCount++;
	}

	public void UnregisterAnt()
	{
		if (AntCount > 0)
		{
			AntCount--;
		}
	}

	public static Color GetColonyColor(ColonyType type)
	{
		return type switch
		{
			ColonyType.Gray => new Color("#969CA3"),
			ColonyType.Yellow => new Color("#E8C34A"),
			ColonyType.Red => new Color("#CB5151"),
			_ => new Color("#52634A")
		};
	}
	
	public void AssignNest(Nest nest)
	{
		ColonyNest = nest;
	}
}
