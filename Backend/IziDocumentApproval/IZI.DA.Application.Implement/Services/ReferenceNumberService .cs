using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IServices;
using System.Data;
using System.Text.RegularExpressions;

namespace IZI.DA.Application.Implement.Services;

public class ReferenceNumberService : IReferenceNumberService
{
    public async Task<string> GenerateAsync(IDbConnection connection, IDbTransaction tran, string moduleType, string prefix)
    {
        // Dùng lock cấp DB để tránh race condition nhiều instance
        await connection.ExecuteAsync(
            @"EXEC sp_getapplock 
              @Resource = @Resource, 
              @LockMode = 'Exclusive', 
              @LockOwner = 'Transaction'",
            new { Resource = $"RefNumber_{moduleType}" }, tran);

        // Lấy ReferenceNumber config theo module
        var refEntity = await connection.QueryFirstOrDefaultAsync<ReferenceNumberDTO>(
            "SELECT TOP 1 * FROM [dbo].[ReferenceNumbers] WHERE ModuleType = @ModuleType",
            new { ModuleType = moduleType },
            transaction: tran
        );

        //if (refEntity == null)
        //    throw new Exception($"Không tìm thấy ReferenceNumber cho ModuleType = {moduleType}");

        if (refEntity == null)
        {
            refEntity = new ReferenceNumberDTO
            {
                Id = Guid.NewGuid(),
                ModuleType = moduleType,
                Formula = prefix.ToUpper() + "-{AutoNumberLength:7}-{Year}",
                CurrentNumber = 0,
                IsNewYearReset = true,
                CurrentYear = 0,
                Created = DateTimeOffset.Now,
                Modified = DateTimeOffset.Now
            };

            await connection.ExecuteAsync(@"INSERT INTO [dbo].[ReferenceNumbers] 
              (Id, ModuleType, CurrentNumber, IsNewYearReset, Formula, CurrentYear, Created, Modified)
              VALUES 
             (@Id, @ModuleType, @CurrentNumber, @IsNewYearReset, @Formula, @CurrentYear, @Created, @Modified)",
                refEntity,
                transaction: tran
            );
        }

        // Reset theo năm hoặc tăng số
        if ((refEntity.IsNewYearReset && refEntity.CurrentYear != DateTime.Now.Year) || refEntity.CurrentYear == 0)
        {
            refEntity.CurrentNumber = 1;
            refEntity.CurrentYear = DateTime.Now.Year;
        }
        else
        {
            refEntity.CurrentNumber++;
        }

        // Update DB sau khi tăng số
        await connection.ExecuteAsync(
            @"UPDATE [dbo].[ReferenceNumbers] 
          SET CurrentNumber = @CurrentNumber, 
              CurrentYear = @CurrentYear, 
              Modified = @Modified
          WHERE Id = @Id",
            new
            {
                refEntity.CurrentNumber,
                refEntity.CurrentYear,
                Modified = DateTimeOffset.Now,
                refEntity.Id
            },
            transaction: tran
        );

        // Sinh ReferenceNumber theo Formula
        var result = refEntity.Formula;
        var tokens = FindFieldTokens(result);
        foreach (var token in tokens)
        {
            switch (token.ToLower())
            {
                case "{year}":
                    result = result.Replace(token, refEntity.CurrentYear.ToString());
                    break;
                default:
                    var tokenParts = token.Trim('{', '}').Split(':');
                    if (tokenParts.Length > 1)
                    {
                        result = result.Replace(token,
                            refEntity.CurrentNumber.ToString($"D{tokenParts[1]}"));
                    }
                    break;
            }
        }

        return result;
    }

    private IEnumerable<string> FindFieldTokens(string str)
    {
        return FindTokens(str, @"\{[\d\w\s\:]*\}");
    }

    private IEnumerable<string> FindTokens(string str, string pattern)
    {
        var regex = new Regex(pattern);
        var matches = regex.Matches(str);
        foreach (Match match in matches)
        {
            yield return match.Value;
        }
    }

}

