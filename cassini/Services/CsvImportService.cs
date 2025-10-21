using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using cassini.EF;

namespace cassini.Services;

/// <summary>
/// 📥 Service for importing Cassini observation data from CSV files
/// </summary>
public class CsvImportService
{
	private readonly CassiniContext _context;
	private readonly ILogger<CsvImportService> _logger;

	public CsvImportService(CassiniContext context, ILogger<CsvImportService> logger)
	{
		_context = context;
		_logger = logger;
	}

	public async Task<int> ImportObservationsAsync(string csvFilePath)
	{
		_logger.LogInformation("Starting CSV import from {FilePath}", csvFilePath);

		var config = new CsvConfiguration(CultureInfo.InvariantCulture)
		{
			HasHeaderRecord = true,
			TrimOptions = TrimOptions.Trim,
			BadDataFound = context =>
			{
				_logger.LogWarning("Bad data found at row {Row}: {RawRecord}", 
					context.Context.Parser?.Row ?? 0, 
					context.RawRecord);
			}
		};

		using var reader = new StreamReader(csvFilePath);
		using var csv = new CsvReader(reader, config);

		csv.Context.RegisterClassMap<ObservationMap>();

		var records = csv.GetRecords<CsvObservationRecord>().ToList();
		_logger.LogInformation("Read {Count} records from CSV", records.Count);

		// Apply database migration if needed
		await _context.Database.MigrateAsync();

		var imported = 0;
		foreach (var record in records)
		{
			try
			{
				var observation = new Observation
				{
					StartTimeUtc = record.StartTimeUtc,
					Duration = record.Duration,
					Date = record.Date,
					Team = record.Team,
					SpassType = record.SpassType,
					Target = record.Target,
					RequestName = record.RequestName,
					LibraryDefinition = record.LibraryDefinition,
					Title = record.Title,
					Description = record.Description
				};

				_context.Observations.Add(observation);
				imported++;

				// Batch save every 1000 records for performance
				if (imported % 1000 == 0)
				{
					await _context.SaveChangesAsync();
					_logger.LogInformation("Saved batch: {Count} records", imported);
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error importing record at line {Line}", csv.Context.Parser?.Row ?? 0);
			}
		}

		// Save remaining records
		await _context.SaveChangesAsync();
		_logger.LogInformation("CSV import completed. Total records imported: {Count}", imported);

		return imported;
	}

	public async Task<int> GetObservationCountAsync()
	{
		return await _context.Observations.CountAsync();
	}
}

/// <summary>
/// 📋 Represents a CSV record for observation data
/// </summary>
public class CsvObservationRecord
{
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
}

/// <summary>
/// 🗺️ CSV mapping configuration for observation records
/// </summary>
public class ObservationMap : ClassMap<CsvObservationRecord>
{
	public ObservationMap()
	{
		Map(m => m.StartTimeUtc).Name("start_time_utc");
		Map(m => m.Duration).Name("duration");
		Map(m => m.Date).Name("date");
		Map(m => m.Team).Name("team");
		Map(m => m.SpassType).Name("spass_type");
		Map(m => m.Target).Name("target");
		Map(m => m.RequestName).Name("request_name");
		Map(m => m.LibraryDefinition).Name("library_definition");
		Map(m => m.Title).Name("title");
		Map(m => m.Description).Name("description");
	}
}
