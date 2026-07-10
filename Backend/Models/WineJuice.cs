namespace Backend.Models;

public class WineJuice
{
    public int Id { get; set; }
    public double Volume { get; set; }
    public double Percentage { get; set; }
    public int JuiceId { get; set; }
    public Juice? Juice { get; set; }
}