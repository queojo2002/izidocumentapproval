using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Presentation.Validation.Models.Unit;

namespace IZI.DA.Presentation.Validation.Models.User
{
    public class UserUnitRequest
    {
        public Guid? Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public DateTime BirthDay { get; set; }
        public string? Description { get; set; }
        public string? Phone { get; set; }
        public Guid? UserTypeId { get; set; }
        public string? Address { get; set; }
        public int? Status { get; set; }
        public Guid UnitId { get; set; }
        public bool IsActive { get; set; }
        public string? Positions { get; set; }
        public List<UnitRequest> UserUnitList { get; set; }
        public List<UserTypeDTO> UserTypeList { get; set; }
    }
}
