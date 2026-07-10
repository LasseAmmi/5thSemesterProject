using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

public class JuicesModel : PageModel
{
    private readonly HttpClient _httpClient;

    public JuicesModel(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("backend");
    }

    [BindProperty]
    public Juice NewJuice { get; set; } = new Juice { ProductionDate = DateTime.Today };
    public List<Juice> Juices { get; set; } = new List<Juice>();
    public List<SelectListItem> JuiceTypes { get; set; } = new List<SelectListItem>();

    // Populate the list of available juice types for dropdowns.
    public void PopulateJuiceTypes()
    {
        JuiceTypes = Enum.GetValues<JuiceType>()
            .Cast<JuiceType>()
            .Select(type => new SelectListItem(type.ToString(), ((int)type).ToString()))
            .ToList();
    }

    // Handles GET requests for the juices page.
    // Fetches the list of juices from the backend API and populates.
    public void OnGet()
    {
        PopulateJuiceTypes();
        Juices = _httpClient.GetFromJsonAsync<List<Juice>>("api/juice").GetAwaiter().GetResult();
        if (Juices == null)
        {
            Juices = new List<Juice>();
        }
    }

    // Handles POST requests for creating a new juice.
    // Validates input, posts to the backend and handles backend errors.
    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            PopulateJuiceTypes();
            return Page();
        }

        var response = _httpClient.PostAsJsonAsync("api/juice", NewJuice).GetAwaiter().GetResult();
        if (!response.IsSuccessStatusCode)
        {
            PopulateJuiceTypes();
            ModelState.AddModelError(string.Empty, $"Backend error: {(int)response.StatusCode} {response.ReasonPhrase}");
            return Page();
        }

        return RedirectToPage();
    }

    // Handles POST requests to delete a juice by id and redirects back to the page.
    // The id of the juice to delete.</param>
    public IActionResult OnPostDelete(int id)
    {
        _httpClient.DeleteAsync($"api/juice/{id}").GetAwaiter().GetResult();
        return RedirectToPage();
    }
}
