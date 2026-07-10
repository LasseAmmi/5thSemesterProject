using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;
using System.Text.Json;

public class GrapesModel : PageModel
{
    private readonly HttpClient _httpClient;

    public GrapesModel(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("backend");
    }

    [BindProperty]
    public Grape NewGrape { get; set; } = new Grape();
    public List<Grape> Grapes { get; set; } = new List<Grape>();

    // Handles GET requests for the grapes page.
    // Fetches the list of grapes from the backend API and populates.
    public void OnGet()
    {
        Grapes = _httpClient.GetFromJsonAsync<List<Grape>>("api/grape").GetAwaiter().GetResult();
        if (Grapes == null)
        {
            Grapes = new List<Grape>();
        }
    }

    // Handles POST requests when adding a new grape.
    // Sends the <see cref="NewGrape"/> to the backend and redirects back to the page.
    public IActionResult OnPost()
    {
        _httpClient.PostAsJsonAsync("api/grape", NewGrape).GetAwaiter().GetResult();
        return RedirectToPage();
    }

    // Handles POST requests to delete a grape by id.
    // Calls the backend DELETE endpoint and redirects back to the page.
    // The id of the grape to delete.</param>
    public IActionResult OnPostDelete(int id)
    {
        _httpClient.DeleteAsync($"api/grape/{id}").GetAwaiter().GetResult();
        return RedirectToPage();
    }
}
