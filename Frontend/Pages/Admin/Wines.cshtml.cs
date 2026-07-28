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
    public List<Juice> AvailableJuices { get; set; } = new List<Juice>();

    public void OnGet()
    {
        try
        {
            Wines = _httpClient.GetFromJsonAsync<List<Wine>>("api/wine").GetAwaiter().GetResult() ?? new List<Wine>();
            AvailableJuices = _httpClient.GetFromJsonAsync<List<Juice>>("api/juice").GetAwaiter().GetResult() ?? new List<Juice>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading wines or juices: {ex.Message}");
            Wines = new List<Wine>();
            AvailableJuices = new List<Juice>();
        }
    }

    // Handles GET requests for the wines admin page and loads wine list.
    public IActionResult OnPost()
    {
        try
        {
            NewWine.WineJuices = ParseWineJuices(WineJuiceData);
            _httpClient.PostAsJsonAsync("api/wine", NewWine).GetAwaiter().GetResult();
            return RedirectToPage();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating wine: {ex.Message}");
            return Page();
        }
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
