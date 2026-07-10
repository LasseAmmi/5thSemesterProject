using Backend.DAL;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API;

// Controller for juice management.
// Base URL: api/juice
[ApiController]
[Route("api/[controller]")]
public class JuiceController : ControllerBase
{
    private readonly IJuiceDAO _juiceDAO;

    public JuiceController(IJuiceDAO juiceDAO)
    {
        _juiceDAO = juiceDAO;
    }


    // Returns all juices.
    // URL: GET api/juice
    [HttpGet]
    public ActionResult<List<Juice>> GetAllJuices()
    {
        try
        {
            return Ok(_juiceDAO.GetAllJuices());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving juices: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving juices" });
        }
    }

    // Returns a specific juice by id.
    // URL: GET api/juice/{id}
    [HttpGet("{id}")]
    public ActionResult<Juice> GetJuiceById(int id)
    {
        try
        {
            var juice = _juiceDAO.GetJuiceById(id);
            if (juice == null) return NotFound();
            return Ok(juice);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving juice: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving the juice" });
        }
    }

    // Creates a new juice.
    // URL: POST api/juice
    [HttpPost]
    public ActionResult<Juice> CreateJuice([FromBody] Juice juice)
    {
        try
        {
            juice.Id = _juiceDAO.CreateJuice(juice);
            return CreatedAtAction(nameof(GetJuiceById), new { id = juice.Id }, juice);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating juice: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while creating the juice" });
        }
    }

    // Updates an existing juice.
    // URL: PUT api/juice/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateJuice(int id, [FromBody] Juice juice)
    {
        try
        {
            juice.Id = id;
            if (_juiceDAO.UpdateJuice(juice))
            {
                return NoContent();
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating juice: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while updating the juice" });
        }
    }

    // Deletes a juice by id.
    // URL: DELETE api/juice/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteJuice(int id)
    {
        try
        {
            if (_juiceDAO.DeleteJuice(id))
            {
                return NoContent();
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting juice: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while deleting the juice" });
        }
    }
}
