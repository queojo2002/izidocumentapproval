namespace IZI.DA.Application.Queries.Queries.CashFlow;

public static class CashFlowTemplateSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM CashFlowTemplate Order By Created DESC";

    public const string QueryGetById = @"SELECT * FROM CashFlowTemplate WHERE Id = @Id Order By Created DESC";

    public const string QueryInsert = @"
            INSERT INTO CashFlowTemplate (
                Id, 
                Name, 
                Note, 
                IsDefault, 
                Created,
                Modified,
                CreatedById, 
                ModifiedById,
                CreatedBy, 
                ModifiedBy,
                CreatedByFullName,
                ModifiedByFullName)
            VALUES 
               (@Id, 
                @Name, 
                @Note, 
                @IsDefault,
                @Created,
                @Modified,
                @CreatedById, 
                @ModifiedById,
                @CreatedBy, 
                @ModifiedBy,
                @CreatedByFullName,
                @ModifiedByFullName)";

    public const string QueryUpdate = @"    
                Update
                    CashFlowTemplate 
                SET 
                    Name = @Name, 
                    Note = @Note, 
                    IsDefault = @IsDefault,
                    Modified = @Modified,
                    ModifiedById = @ModifiedById,
                    ModifiedBy = @ModifiedBy,
                    ModifiedByFullName = @ModifiedByFullName
                WHERE   
                    Id = @Id";

    public const string QueryDeleteById = @"Delete FROM CashFlowTemplate Where Id = @Id";
}

