namespace cassini.EF;

/// <summary>
/// 🔄 Represents a Cassini spacecraft pass type
/// </summary>
public class SpassType
{
	public int Id { get; set; }
	public string Name { get; set; } = string.Empty;

	public override string ToString() => Name;
}
