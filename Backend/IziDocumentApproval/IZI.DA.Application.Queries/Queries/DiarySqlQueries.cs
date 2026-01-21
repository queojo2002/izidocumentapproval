namespace IZI.DA.Application.Queries.Queries;

public static class DiarySqlQueries
{
    public const string QuerySaveDiary = @"
    INSERT INTO [dbo].[Diary] ([Id], [Content], [UserId], [DateCreate], [Title], [Operation], [Table], [IsSuccess], [UserName], [WithId]) 
        VALUES  
    (@Id, @Content, @UserId, @DateCreate, @Title, @Operation, @Table, @IsSuccess, @UserName, @WithId)";
}

