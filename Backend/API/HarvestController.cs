using Backend.DAL;
using Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API;

// Controller for harvest management.
// Base URL: api/harvest
[ApiController]
[Route("api/[controller]")]
public class HarvestController : ControllerBase
{
    private readonly IHarvestDAO _harvestDAO;

    public HarvestController(IHarvestDAO harvestDAO)
    {
        _harvestDAO = harvestDAO;
    }

    // Returns all harvest records.
    // URL: GET api/harvest
    [HttpGet]
    public ActionResult<List<Harvest>> GetAllHarvests()
    {
        try
        {
            return Ok(_harvestDAO.GetAllHarvests());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving harvests: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving harvests" });
        }
    }

    // Returns a specific harvest by id.
    // URL: GET api/harvest/{id}
    [HttpGet("{id}")]
    public ActionResult<Harvest> GetHarvestById(int id)
    {
        try
        {
            var harvest = _harvestDAO.GetHarvestById(id);
            if (harvest == null)
            {
                return NotFound();
            }
            return Ok(harvest);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving harvest: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while retrieving the harvest" });
        }
    }

    // Creates a new harvest.
    // URL: POST api/harvest
    [HttpPost]
    public ActionResult<Harvest> CreateHarvest([FromBody] Harvest harvest)
    {
        try
        {
            harvest.Id = _harvestDAO.CreateHarvest(harvest);
            return CreatedAtAction(nameof(GetHarvestById), new { id = harvest.Id }, harvest);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating harvest: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while creating the harvest" });
        }
    }

    // Updates an existing harvest.
    // URL: PUT api/harvest/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateHarvest(int id, [FromBody] Harvest harvest)
    {
        try
        {
            harvest.Id = id;
            if (_harvestDAO.UpdateHarvest(harvest))
            {
                return NoContent();
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating harvest: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while updating the harvest" });
        }
    }

    // Deletes a harvest by id.
    // URL: DELETE api/harvest/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteHarvest(int id)
    {
        try
        {
            if (_harvestDAO.DeleteHarvest(id))
            {
                return NoContent();
            }
            return NotFound();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting harvest: {ex.Message}");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "An error occurred while deleting the harvest" });
        }
    }
}
