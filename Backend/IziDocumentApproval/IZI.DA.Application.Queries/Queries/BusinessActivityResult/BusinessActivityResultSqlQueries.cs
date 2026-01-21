namespace IZI.DA.Application.Queries.Queries.BusinessActivityResult;

public static class BusinessActivityResultSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM BusinessActivityResult Order By Created DESC";

    public const string QueryGetById = @"SELECT * FROM BusinessActivityResult WHERE Id = @Id Order By Created DESC";

    public const string QueryDeleteById = @"DELETE FROM BusinessActivityResult WHERE Id = @Id";

    public const string QueryGetByBusinessActivityResultTemplateId = @"SELECT * FROM BusinessActivityResult WHERE BusinessActivityResultTemplateId = @BusinessActivityResultTemplateId Order By Created DESC";

    public const string QueryInsert = @"
            INSERT INTO BusinessActivityResult (
                Id, 
                BusinessActivityResultTemplateId, 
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
                @BusinessActivityResultTemplateId, 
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
                    BusinessActivityResult 
                SET 
                    BusinessActivityResultTemplateId = @BusinessActivityResultTemplateId, 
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
}

