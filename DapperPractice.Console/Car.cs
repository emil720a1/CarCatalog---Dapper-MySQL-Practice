namespace DefaultNamespace;

public class Car
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public double MaxSpeed { get; set; }

    public override string ToString()
    {
        return $"{Name} - {MaxSpeed}км/ч";
    }
}
