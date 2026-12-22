using System.IO;
using System.Text.Json;
using QuizConfigurator.Models;

namespace QuizConfigurator.Services;

public class PackStorageService
{
    private readonly string filePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "QuizConfigurator", "question-packs.json");

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly SemaphoreSlim saveLock = new(1, 1);

    public async Task<List<QuestionPack>> LoadAsync()
    {
        try
        {
            if (!File.Exists(filePath)) return new List<QuestionPack>();
            await using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read,
                4096, FileOptions.Asynchronous);
            return await JsonSerializer.DeserializeAsync<List<QuestionPack>>(stream, Options)
                   ?? new List<QuestionPack>();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            throw new InvalidOperationException($"Could not load question packs. {ex.Message}", ex);
        }
    }

    public async Task SaveAsync(IEnumerable<QuestionPack> packs)
    {
        await saveLock.WaitAsync();
        try
        {
            var directory = Path.GetDirectoryName(filePath)!;
            Directory.CreateDirectory(directory);
            var tempPath = filePath + ".tmp";
            await using (var stream = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None,
                4096, FileOptions.Asynchronous))
            {
                await JsonSerializer.SerializeAsync(stream, packs, Options);
                await stream.FlushAsync();
            }
            File.Move(tempPath, filePath, true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException($"Could not save question packs. {ex.Message}", ex);
        }
        finally { saveLock.Release(); }
    }
}
