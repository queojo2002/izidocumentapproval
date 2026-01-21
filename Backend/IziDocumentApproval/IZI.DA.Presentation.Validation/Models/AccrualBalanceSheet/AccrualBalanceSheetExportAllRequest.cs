namespace IZI.DA.Presentation.Validation.Models.AccrualBalanceSheet
{
    public class AccrualBalanceSheetExportAllRequest
    {
        public List<string>? AccountNos { get; set; }
        public UpdateAccrualBalanceSheetArgsModel AccrualBalanceSheet { get; set; }
    }

}
