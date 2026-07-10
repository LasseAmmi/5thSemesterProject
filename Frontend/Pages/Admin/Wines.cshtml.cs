using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

public class WinesModel : PageModel
{
    private readonly HttpClient _httpClient;

    public WinesModel(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("backend");
    }

    [BindProperty]
    public Wine NewWine { get; set; } = new Wine();
    [BindProperty]
    public string WineJuiceData { get; set; } = string.Empty;
    public List<Wine> Wines { get; set; } = new List<Wine>();

    public void OnGet()
    {
        Wines = _httpClient.GetFromJsonAsync<List<Wine>>("api/wine").GetAwaiter().GetResult() ?? new List<Wine>();
    }

    // Handles GET requests for the wines admin page and loads wine list.
    public IActionResult OnPost()
    {
        NewWine.WineJuices = ParseWineJuices(WineJuiceData);
        _httpClient.PostAsJsonAsync("api/wine", NewWine).GetAwaiter().GetResult();
        return RedirectToPage();
    }

    // Handles POST requests to delete a wine by id.
    // The id of the wine to delete.</param>
    public IActionResult OnPostDelete(int id)
    {
        _httpClient.DeleteAsync($"api/wine/{id}").GetAwaiter().GetResult();
        return RedirectToPage();
    }

    // helper method to parse the wine juice data from a string into a dictionary.
    // The input string in the format "juiceId:percentage
    private Dictionary<int, int> ParseWineJuices(string input)
    {
        var result = new Dictionary<int, int>();
        if (string.IsNullOrWhiteSpace(input))
        {
            return result;

        }
        foreach (var pair in input.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split(':', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 2 && int.TryParse(parts[0].Trim(), out var juiceId) && int.TryParse(parts[1].Trim(), out var percentage))
            {
                result[juiceId] = percentage;
            }
        }
        return result;
    }
}
