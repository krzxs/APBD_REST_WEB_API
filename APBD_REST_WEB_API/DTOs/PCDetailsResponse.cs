namespace APBD_REST_WEB_API.DTOs;

public class PCDetailsResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public double Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public List<PCComponentDetailsResponse> Components { get; set; } = new List<PCComponentDetailsResponse>();
}

public class PCComponentDetailsResponse
{
    public int Amount { get; set; }
    public ComponentDetailsResponse Component { get; set; } = null!;
}

public class ComponentDetailsResponse
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public ComponentManufacturerDetailsResponse Manufacturer { get; set; } = null!;
    public ComponentTypeDetailsResponse Type { get; set; } = null!;
}

public class ComponentManufacturerDetailsResponse
{
    public int Id { get; set; }
    public string Abbreviation { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public DateOnly FoundationDate { get; set; }
}

public class ComponentTypeDetailsResponse
{
    public int Id { get; set; }
    public string Abbreviation { get; set; } = null!;
    public string Name { get; set; } = null!;
}