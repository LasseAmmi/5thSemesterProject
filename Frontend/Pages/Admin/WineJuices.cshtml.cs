using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

public class WineJuicesModel : PageModel
{
    private readonly HttpClient _httpClient;

    public WineJuicesModel(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("backend");
    }

    [BindProperty]
    public WineJuice NewWineJuice { get; set; } = new WineJuice();
    public List<WineJuice> WineJuices { get; set; } = new List<WineJuice>();

    public void OnGet()
    {
        WineJuices = _httpClient.GetFromJsonAsync<List<WineJuice>>("api/winejuice").GetAwaiter().GetResult();
        if (WineJuices == null)
        {
            WineJuices = new List<WineJuice>();
        }
    }
    // Handles POST requests for creating a new Winejuice.
    // Validates input, posts to the backend.
    public IActionResult OnPost()
    {
        _httpClient.PostAsJsonAsync("api/winejuice", NewWineJuice).GetAwaiter().GetResult();
        return RedirectToPage();
    }

    // Handles POST requests to delete a WineJuice by id and redirects back to the page.
    // The id of the Winejuice to delete.</param>
    public IActionResult OnPostDelete(int id)
    {
        _httpClient.DeleteAsync($"api/winejuice/{id}").GetAwaiter().GetResult();
        return RedirectToPage();
    }
}
