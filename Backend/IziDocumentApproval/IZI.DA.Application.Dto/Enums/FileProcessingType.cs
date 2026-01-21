using System.ComponentModel;

namespace IZI.DA.Application.Dto.Enums
{
    public enum FileProcessingType
    {
        [Description("Company")]
        COMPANY = 1,
        [Description("Financial Account")]
        FINANCIALACCOUNT = 2,
        [Description("General Journal")]
        GENERALJOURNAL = 3
    }
}
