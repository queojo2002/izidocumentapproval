namespace IZI.DA.Application.Queries.Queries;

public static class AppFieldSectionSqlQueries
{
    public const string GetAll = @"SELECT * FROM AppFieldSection ORDER BY Sort";
    public const string GetById = @"SELECT * FROM AppFieldSection Where Id = @Id ORDER BY Sort";
    public const string GetByAppId = @"SELECT * FROM AppFieldSection Where AppId = @AppId ORDER BY Sort";
    public const string Insert = @"INSERT INTO AppFieldSection 
                        (Id, AppId, Name, Sort, Description, CreatedAt, UpdatedAt)
                            VALUES 
                        (@Id, @AppId, @Name, @Sort, @Description, @CreatedAt, @UpdatedAt)";
    public const string Update = @"UPDATE AppFieldSection SET 
                                                    Name = @Name, 
                                                    Sort = @Sort, 
                                                    Description = @Description, 
                                                    UpdatedAt = @UpdatedAt 
                                                WHERE Id = @Id";
    public const string DeleteByList = @"DELETE FROM AppFieldSection WHERE Id IN @Ids";
    public const string DeleteByAppFieldSectionFieldIds = @"DELETE FROM AppFieldSectionField WHERE AppFieldSectionId IN @AppFieldSectionIds";


}

