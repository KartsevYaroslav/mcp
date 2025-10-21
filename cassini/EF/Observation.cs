namespace cassini.EF;

/// <summary>
/// 🛰️ Represents a Cassini mission observation entry
/// </summary>
public class Observation
{
	public int Id { get; set; }
	public string StartTimeUtc { get; set; } = string.Empty;
	public string Duration { get; set; } = string.Empty;
	public string Date { get; set; } = string.Empty;
	public string Team { get; set; } = string.Empty;
	public string SpassType { get; set; } = string.Empty;
	public string Target { get; set; } = string.Empty;
	public string RequestName { get; set; } = string.Empty;
	public string LibraryDefinition { get; set; } = string.Empty;
	public string Title { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;

	public override string ToString() => $"{Team} - {Title} ({Date})";
}
