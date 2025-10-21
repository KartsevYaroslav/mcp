namespace cassini.EF;

/// <summary>
/// 👥 Represents a Cassini mission team
/// </summary>
public class Team
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;

	public override string ToString() => Name;
}
