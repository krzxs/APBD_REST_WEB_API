namespace APBD_REST_WEB_API.Entities;

public class ComponentManufacturer
{
    public int Id { get; set; }
    public string Abbreviation { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public DateOnly FoundationDate { get; set; }

    public List<Component> Components { get; set; } = new List<Component>();
}