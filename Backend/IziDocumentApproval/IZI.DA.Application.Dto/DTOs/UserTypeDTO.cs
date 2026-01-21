namespace IZI.DA.Application.Dto.DTOs;

public class UserTypeDTO
{
    public Guid Id { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public int? Status { get; set; }
    public Guid? CreateBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string TypeCode { get; set; } = string.Empty;
    public Guid? UnitId { get; set; }
}

