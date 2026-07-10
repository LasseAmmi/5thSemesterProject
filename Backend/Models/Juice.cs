namespace Backend.Models;

public class Juice
{
    public int Id { get; set; }
    public DateTime ProductionDate { get; set; }
    public double Volume { get; set; }
    public JuiceType JuiceType { get; set; }
    public int GrapeId { get; set; }
    public Grape? Grape { get; set; }
    public int HarvestId { get; set; }
    public Harvest? Harvest { get; set; }
}

public enum JuiceType
{
    Unpressed,
    Pressed
}