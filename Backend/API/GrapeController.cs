using Microsoft.AspNetCore.Mvc;
using Backend.DAL;
using Backend.Models;

namespace Backend.API;

// Controller for grape management.
// Base URL: api/grape
[ApiController]
[Route("api/[controller]")]
public class GrapeController : ControllerBase
{
    private readonly IGrapeDAO _grapeDAO;

    public GrapeController(IGrapeDAO grapeDAO)
    {
        _grapeDAO = grapeDAO;
    }

    // Returns all grapes.
    // URL: GET api/grape
    [HttpGet]
    public ActionResult<List<Grape>> GetAllGrapes()
    {
        try
        {
            List<Grape> grapes = _grapeDAO.GetAllGrapes();
            return Ok(grapes);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving grapes: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving grapes" });
        }
    }

    // Returns a specific grape by id.
    // URL: GET api/grape/{id}
    [HttpGet("{id}")]
    public ActionResult<Grape> GetGrapeById(int id)
    {
        try
        {
            var grape = _grapeDAO.GetGrapeById(id);
            if (grape == null)
            {
                return NotFound();
            }
            return Ok(grape);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving grape: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving the grape" });
        }
    }

    // Creates a new grape.
    // URL: POST api/grape
    [HttpPost]
    public ActionResult<Grape> AddGrape([FromBody] Grape grape)
    {
        try
        {
            var insertedId = _grapeDAO.CreateGrape(grape);
            grape.Id = insertedId;
            return CreatedAtAction(nameof(GetGrapeById), new { id = grape.Id }, grape);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding grape: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while adding the grape" });
        }
    }

    // Updates an existing grape.
    // URL: PUT api/grape/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateGrape(int id, [FromBody] Grape grape)
    {
        try
        {
            var existingGrape = _grapeDAO.GetGrapeById(id);
            if (existingGrape == null)
            {
                return NotFound();
            }
            grape.Id = id;
            _grapeDAO.UpdateGrape(grape);
            return NoContent();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating grape: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while updating the grape" });
        }
    }
    
    // Deletes a grape by id.
    // URL: DELETE api/grape/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteGrape(int id)
    {
        try
        {
            var grape = _grapeDAO.GetGrapeById(id);
            if (grape == null)
            {
                return NotFound();
            }
            _grapeDAO.DeleteGrape(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting grape: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while deleting the grape" });
        }
    }
}