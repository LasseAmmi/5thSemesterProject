using Backend.DAL;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API;

// Controller for wine juice management.
// Base URL: api/winejuice
[ApiController]
[Route("api/[controller]")]
public class WineJuiceController : ControllerBase
{
    private readonly IWineJuiceDAO _wineJuiceDAO;

    public WineJuiceController(IWineJuiceDAO wineJuiceDAO)
    {
        _wineJuiceDAO = wineJuiceDAO;
    }

    // Returns all wine juice records.
    // URL: GET api/winejuice
    [HttpGet]
    public ActionResult<List<WineJuice>> GetAllWineJuices()
    {
        try
        {
            return Ok(_wineJuiceDAO.GetAllWineJuices());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving wine juices: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving wine juices" });
        }
    }

    // Returns a specific wine juice record by id.
    // URL: GET api/winejuice/{id}
    [HttpGet("{id}")]
    public ActionResult<WineJuice> GetWineJuiceById(int id)
    {
        try
        {
            var wineJuice = _wineJuiceDAO.GetWineJuiceById(id);
            if (wineJuice == null)
            {
                return NotFound();
            }
            return Ok(wineJuice);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving wine juice: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving the wine juice" });
        }
    }

    // Creates a new wine juice record.
    // URL: POST api/winejuice
    [HttpPost]
    public ActionResult<WineJuice> CreateWineJuice([FromBody] WineJuice wineJuice)
    {
        try
        {
            wineJuice.Id = _wineJuiceDAO.CreateWineJuice(wineJuice);
            return CreatedAtAction(nameof(GetWineJuiceById), new { id = wineJuice.Id }, wineJuice);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating wine juice: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while creating the wine juice" });
        }
    }

    // Updates an existing wine juice record.
    // URL: PUT api/winejuice/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateWineJuice(int id, [FromBody] WineJuice wineJuice)
    {
        try
        {
            wineJuice.Id = id;
            if (_wineJuiceDAO.UpdateWineJuice(wineJuice))
            {
                return NoContent();
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating wine juice: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while updating the wine juice" });
        }
    }

    // Deletes a wine juice record by id.
    // URL: DELETE api/winejuice/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteWineJuice(int id)
    {
        try
        {
            if (_wineJuiceDAO.DeleteWineJuice(id))
            {
                return NoContent();
            }

            return NotFound();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting wine juice: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while deleting the wine juice" });
        }
    }
}
