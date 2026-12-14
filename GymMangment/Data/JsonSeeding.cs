using GymMangment.Contexts;
using GymMangment.Entityes;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymMangment.DataSeeding
{
    public static class JsonSeeding
    {
        public static async Task SeedingDataAsync<T>(GymContext _context, string fileName, string folderName, ILogger<Program> logger, CancellationToken ct = default) where T : BaseEntitey
        {
            try
            {

                if (!_context.Set<T>().Any<T>())
                {
                    var Objects = GetDataToSeeding<T>(fileName, folderName);
                    if (Objects.Count == 0)
                        throw new Exception("No Data To Insert");

                    await _context.AddRangeAsync(Objects, ct);
                    logger.LogInformation($"{Objects.Count} - Seedid For {fileName}");
                    if (_context.ChangeTracker.HasChanges())
                        await _context.SaveChangesAsync(ct);
                }
            }
            catch (Exception ex)
            {
                logger.LogError($"{ex} - When Save This File {fileName}");
                throw;

            }
        }
    
            
        



        private static List<T> GetDataToSeeding<T>(string fileName ,string folderPath ) 
        {
            // Create the full path 
            var filePath = Path.Combine(folderPath,fileName);
            // Check if file exists 
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"{filePath} - Not found");
            // Read Data From The File
            var data = File.ReadAllText(filePath);
            if (data == null) return [];
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                NumberHandling = JsonNumberHandling.AllowReadingFromString

            };
            options.Converters.Add( new JsonStringEnumConverter()  );
            // DeSerializeion
            return JsonSerializer.Deserialize<List<T>>( data, options ) ?? [];

        }
    }


}
