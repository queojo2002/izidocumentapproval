using System.Data;

namespace IZI.DA.Application.Interface.Interface.IServices;

public interface IReferenceNumberService
{
    Task<string> GenerateAsync(IDbConnection connection, IDbTransaction tran, string moduleType, string prefix);
}

