namespace IZI.DA.Domain.Core.Entities;

public class Province
{
    public int Id { get; set; }
    public string? Type { get; set; }
    public string? NameProvince { get; set; }
}

public class ProvinceWithWards : Province
{
    public List<Ward>? Wards { get; set; }
}