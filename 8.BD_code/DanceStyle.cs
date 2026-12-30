namespace DanceSchoolCrud;

/// <summary>Танцевальное направление.</summary>
public sealed class DanceStyle
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
}
