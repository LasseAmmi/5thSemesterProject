using System.Collections.Generic;

public class Wine
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int VintageYear { get; set; }
    public Dictionary<int, int> WineJuices { get; set; } = new Dictionary<int, int>();
    public double Volume { get; set; }
}
