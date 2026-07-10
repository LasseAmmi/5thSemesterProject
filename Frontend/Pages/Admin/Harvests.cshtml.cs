using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

public class HarvestsModel : PageModel
{
    private readonly HttpClient _httpClient;

    public HarvestsModel(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("backend");
    }

    [BindProperty]
    public Harvest NewHarvest { get; set; } = new Harvest { HarvestDate = DateTime.Today };
    public List<Harvest> Harvests { get; set; } = new List<Harvest>();

    // Handles GET requests for the harvests page.
    // Fetches the list of harvests from the backend API and populates.
    public void OnGet()
    {
        Harvests = _httpClient.GetFromJsonAsync<List<Harvest>>("api/harvest").GetAwaiter().GetResult();
        if (Harvests == null)
        {
            Harvests = new List<Harvest>();
        }
    }

    // Handles GET requests for the harvests admin page.
    // Loads harvests from the backend into <see cref="Harvests"/>.
    public IActionResult OnPost()
    {
        _httpClient.PostAsJsonAsync("api/harvest", NewHarvest).GetAwaiter().GetResult();
        return RedirectToPage();
    }

    // Handles POST requests to delete a harvest by id.
    // Calls backend DELETE and redirects back to the page.
    // The id of the harvest to delete.</param>
    public IActionResult OnPostDelete(int id)
    {
        _httpClient.DeleteAsync($"api/harvest/{id}").GetAwaiter().GetResult();
        return RedirectToPage();
    }
}
