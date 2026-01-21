using System.ComponentModel.DataAnnotations;

namespace IZI.DA.Application.Dto.Args.BusinessPlan;
public class GenerateBusinessPlanArgs : IValidatableObject
{
    [Required(ErrorMessage = "BusinessPlanTemplateId is required.")]
    public Guid BusinessPlanTemplateId { get; set; }
    [Required(ErrorMessage = "FromDate is required.")]
    public DateTimeOffset FromDate { get; set; }
    [Required(ErrorMessage = "ToDate is required.")]
    public DateTimeOffset ToDate { get; set; }
    public Guid? CompanyId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ToDate < FromDate)
        {
            yield return new ValidationResult("ToDate must be greater than or equal to FromDate.", new[] { nameof(ToDate) });
        }
    }
}