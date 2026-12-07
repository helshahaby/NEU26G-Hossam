using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using QuizConfigurator.Models;

namespace QuizConfigurator.Services;

public class TriviaCategory
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    public override string ToString() => Name;
}

public class OpenTriviaService
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public async Task<List<TriviaCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var dto = await Http.GetFromJsonAsync<CategoryResponse>(
                "https://opentdb.com/api_category.php", cancellationToken);
            return dto?.Categories ?? new List<TriviaCategory>();
        }
        catch (HttpRequestException ex) { throw new InvalidOperationException($"Could not connect to Open Trivia DB: {ex.Message}", ex); }
        catch (TaskCanceledException ex) { throw new InvalidOperationException("The category request timed out.", ex); }
        catch (JsonException ex) { throw new InvalidOperationException("The category response was not valid JSON.", ex); }
    }

    public async Task<List<Question>> GetQuestionsAsync(int amount, int? categoryId, Difficulty difficulty,
        CancellationToken cancellationToken = default)
    {
        var query = $"amount={amount}&type=multiple";
        if (categoryId.HasValue) query += $"&category={categoryId.Value}";
        if (difficulty != Difficulty.Any) query += $"&difficulty={difficulty.ToString().ToLowerInvariant()}";
        try
        {
            using var response = await Http.GetAsync($"https://opentdb.com/api.php?{query}", cancellationToken);
            response.EnsureSuccessStatusCode();
            var dto = await response.Content.ReadFromJsonAsync<TriviaResponse>(cancellationToken: cancellationToken);
            if (dto is null) throw new InvalidOperationException("The API returned an empty response.");
            if (dto.ResponseCode != 0) throw new InvalidOperationException(MapResponseCode(dto.ResponseCode));
            var imported = new List<Question>();
            foreach (var result in dto.Results)
            {
                var correct = WebUtility.HtmlDecode(result.CorrectAnswer);
                var answers = result.IncorrectAnswers.Select(WebUtility.HtmlDecode).Append(correct)
                    .OrderBy(_ => Random.Shared.Next()).ToList();
                imported.Add(new Question
                {
                    Text = WebUtility.HtmlDecode(result.Question),
                    Answers = answers,
                    CorrectAnswerIndex = answers.IndexOf(correct)
                });
            }
            return imported;
        }
        catch (HttpRequestException ex) { throw new InvalidOperationException($"Network/API error: {ex.Message}", ex); }
        catch (TaskCanceledException ex) { throw new InvalidOperationException("The question request timed out.", ex); }
        catch (JsonException ex) { throw new InvalidOperationException("The API returned an unexpected response format.", ex); }
    }

    private static string MapResponseCode(int code) => code switch
    {
        1 => "Not enough questions are available for this selection. Try fewer questions or another category/difficulty.",
        2 => "The API rejected an invalid parameter.",
        3 => "The session token was not found.",
        4 => "The session token has no questions remaining.",
        5 => "The API rate limit was reached. Wait a few seconds and try again.",
        _ => $"Open Trivia DB returned error code {code}."
    };

    private sealed class CategoryResponse
    {
        [JsonPropertyName("trivia_categories")] public List<TriviaCategory> Categories { get; set; } = new();
    }
    private sealed class TriviaResponse
    {
        [JsonPropertyName("response_code")] public int ResponseCode { get; set; }
        [JsonPropertyName("results")] public List<TriviaQuestionDto> Results { get; set; } = new();
    }
    private sealed class TriviaQuestionDto
    {
        [JsonPropertyName("question")] public string Question { get; set; } = "";
        [JsonPropertyName("correct_answer")] public string CorrectAnswer { get; set; } = "";
        [JsonPropertyName("incorrect_answers")] public List<string> IncorrectAnswers { get; set; } = new();
    }
}
