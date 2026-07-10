using Backend.DAL;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API;

// Controller for wine management.
// Base URL: api/wine
[ApiController]
[Route("api/[controller]")]
public class WineController : ControllerBase
{
    private readonly IWineDAO _wineDAO;

    public WineController(IWineDAO wineDAO)
    {
        _wineDAO = wineDAO;
    }

    // Returns all wines.
    // URL: GET api/wine
    [HttpGet]
    public ActionResult<List<Wine>> GetAllWines()
    {
        try
        {
            return Ok(_wineDAO.GetAllWines());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving wines: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving wines" });
        }
    }

    // Returns a specific wine by id.
    // URL: GET api/wine/{id}
    [HttpGet("{id}")]
    public ActionResult<Wine> GetWineById(int id)
    {
        try
        {
            var wine = _wineDAO.GetWineById(id);
            if (wine == null) return NotFound();
            return Ok(wine);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving wine: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving the wine" });
        }
    }

    // Creates a new wine.
    // URL: POST api/wine
    [HttpPost]
    public ActionResult<Wine> CreateWine([FromBody] Wine wine)
    {
        try
        {
            if (wine.WineJuices == null)
            {
                wine.WineJuices = new Dictionary<int, int>();
            }
            wine.Id = _wineDAO.CreateWine(wine);
            var createdWine = _wineDAO.GetWineById(wine.Id);
            return CreatedAtAction(nameof(GetWineById), new { id = wine.Id }, createdWine);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating wine: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while creating the wine" });
        }
    }

    // Updates an existing wine.
    // URL: PUT api/wine/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateWine(int id, [FromBody] Wine wine)
    {
        try
        {
            if (wine.WineJuices == null)
            {
                wine.WineJuices = new Dictionary<int, int>();
            }
            wine.Id = id;
            return _wineDAO.UpdateWine(wine) ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating wine: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while updating the wine" });
        }
    }

    // Deletes a wine by id.
    // URL: DELETE api/wine/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteWine(int id)
    {
        try
        {
            return _wineDAO.DeleteWine(id) ? NoContent() : NotFound();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting wine: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while deleting the wine" });
        }
    }
}
