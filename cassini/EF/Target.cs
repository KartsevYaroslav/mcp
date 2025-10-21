namespace cassini.EF;

/// <summary>
/// 🎯 Represents an observation target (celestial body or location)
/// </summary>
public class Target
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;

	public override string ToString() => Name;
}
