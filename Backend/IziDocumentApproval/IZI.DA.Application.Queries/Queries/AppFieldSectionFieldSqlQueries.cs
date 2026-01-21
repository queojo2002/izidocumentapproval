namespace IZI.DA.Application.Queries.Queries;

public static class AppFieldSectionFieldSqlQueries
{
    public const string QueryGetAll = @"SELECT * FROM AppFieldSectionField ORDER BY Sort";
    public const string GetByAppFieldSectionId = @"SELECT * FROM AppFieldSectionField WHERE AppFieldSectionId = @AppFieldSectionId ORDER BY Sort";
    public const string GetByAppId = @"
										Select 
											af.*
										FROM 
											AppFieldSectionField afsf
										INNER JOIN 
											AppFieldSection afs ON afsf.AppFieldSectionId = afs.Id
										INNER JOIN 
											AppField af ON af.Id = afsf.AppFieldId
										Where 
											afs.AppId = @AppId
										Order by 
											af.Sort";

    public const string QueryUpdateSort = @"UPDATE AppFieldSectionField SET Sort = @Sort Where Id = @Id";
}

