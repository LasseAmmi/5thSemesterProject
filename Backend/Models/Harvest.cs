namespace Backend.Models;

public class Harvest
{
    public int Id { get; set; }
    public double Weight { get; set; }
    public DateTime HarvestDate { get; set; }
    public int GrapeId { get; set; }
    public Grape? Grape { get; set; }
}