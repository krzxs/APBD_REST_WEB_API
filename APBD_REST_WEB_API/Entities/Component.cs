namespace APBD_REST_WEB_API.Entities;

public class Component
{
    public String Code { get; set; }
    public String Name { get; set; }
    public String Description { get; set; }

    public int ComponentManufacturersId { get; set; }
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;

    public int ComponentTypesId { get; set; }
    public ComponentType ComponentType { get; set; }

    public List<PCComponent> PCComponents { get; set; } = new List<PCComponent>();
}