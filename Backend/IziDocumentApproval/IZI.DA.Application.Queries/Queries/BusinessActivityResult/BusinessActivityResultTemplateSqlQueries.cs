namespace IZI.DA.Application.Queries.Queries.BusinessActivityResult;

public static class BusinessActivityResultTemplateSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM BusinessActivityResultTemplate Order By Created DESC";

    public const string QueryGetById = @"SELECT * FROM BusinessActivityResultTemplate WHERE Id = @Id Order By Created DESC";

    public const string QueryInsert = @"
            INSERT INTO BusinessActivityResultTemplate (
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
                    BusinessActivityResultTemplate 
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

    public const string QueryDeleteById = @"Delete FROM BusinessActivityResultTemplate Where Id = @Id";
}

