namespace IZI.DA.Application.Dto.DTOs.Custom;

public class AppFieldCustom
{
    public AppDTO? App { get; set; }
    public List<AppFieldDTO>? AppFields { get; set; }
    public List<AppFieldWithSections>? AppFieldsWithSections { get; set; }
    public List<dynamic>? Data { get; set; }
    public List<UnitAndRoleCustom>? ListRoleAccept { get; set; }
}

public class UnitAndRoleCustom
{
    public Guid UnitId { get; set; }
    public Guid RoleId { get; set; }
}

public class AppFieldWithSections
{
    public AppFieldSectionDTO? AppFieldSection { get; set; }
    public List<AppFieldDTO>? AppFields { get; set; }

}