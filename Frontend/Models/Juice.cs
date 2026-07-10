public class Juice
{
    public int Id { get; set; }
    public DateTime ProductionDate { get; set; }
    public double Volume { get; set; }
    public JuiceType JuiceType { get; set; }
    public int GrapeId { get; set; }
    public int HarvestId { get; set; }
}

public enum JuiceType
{
    Unpressed,
    Pressed
}
