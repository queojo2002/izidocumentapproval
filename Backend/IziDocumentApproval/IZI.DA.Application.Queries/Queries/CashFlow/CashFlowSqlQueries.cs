namespace IZI.DA.Application.Queries.Queries.CashFlow;

public static class CashFlowSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM CashFlow Order By Created DESC";

    public const string QueryGetById = @"SELECT * FROM CashFlow WHERE Id = @Id Order By Created DESC";

    public const string QueryGetByCashFlowTemplateId = @"SELECT * FROM CashFlow WHERE CashFlowTemplateId = @CashFlowTemplateId Order By Created DESC";

    public const string QueryInsert = @"
            INSERT INTO CashFlow (
                Id, 
                CashFlowTemplateId, 
                ReferenceNumber, 
                Year, 
                Filter, 
                CompanyId,
                Name,
                IsDeleted,
                Status,
                Created,
                Modified,
                CreatedById, 
                ModifiedById,
                CreatedBy, 
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName,FileName)
            VALUES 
               (@Id, 
                @CashFlowTemplateId, 
                @ReferenceNumber, 
                @Year, 
                @Filter, 
                @CompanyId,
                @Name,
                @IsDeleted,
                @Status,
                @Created,
                @Modified,
                @CreatedById, 
                @ModifiedById,
                @CreatedBy, 
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName,@FileName)";

    public const string QueryUpdate = @"    
                Update
                    CashFlow 
                SET 
                    CashFlowTemplateId = @CashFlowTemplateId, 
                    Year = @Year, 
                    Filter = @Filter, 
                    CompanyId = @CompanyId,
                    Name = @Name,
                    IsDeleted = @IsDeleted,
                    Modified = @Modified,
                    ModifiedById = @ModifiedById,
                    ModifiedBy = @ModifiedBy,
                    ModifiedByFullName = @ModifiedByFullName
            WHERE Id = @Id";

    public const string QueryDeleteById = @"DELETE FROM CashFlow WHERE Id = @Id";
}

