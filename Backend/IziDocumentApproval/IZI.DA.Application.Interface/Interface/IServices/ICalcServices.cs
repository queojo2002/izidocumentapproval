using System.Data;

namespace IZI.DA.Application.Interface.Interface.IServices;

public interface ICalcServices
{
    public Task<decimal> Calc_SDDKNOAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null);
    public Task<decimal> Calc_SDDKCOAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null);
    public Task<decimal> Calc_PSNOAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null);
    public Task<decimal> Calc_PSCOAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null);
    public Task<decimal> Calc_NCKAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null);
    public Task<decimal> Calc_CCKAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, Guid? departmentId = null);
    public Task<decimal> Calc_NPSDUAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, string contraGroupAccountStr, Guid? departmentId = null);
    public Task<decimal> Calc_CPSDUAsync(IDbConnection connection, IDbTransaction tran, DateTime fromDate, DateTime toDate, string financialAccountStr, string contraGroupAccountStr, Guid? departmentId = null);
}

