namespace IZI.DA.Application.Queries.Queries;

public static class UserRoleSqlQueries
{
    public const string QueryGetAllUserRoleByIdUser = @"Select * from UserRole where IdUser = @IdUser";

    public const string QueryDeleteUserRoleByIdUser = @"Delete from UserRole where IdUser = @IdUser";

    public const string InsertUserRole = "Insert into dbo.UserRole (Id, IdRole, IdUser) values (@Id, @IdRole, @IdUser)";

    public const string QueryGetUserRoleByIdRole = @"Select * from UserRole Where IdRole = @IdRole";

    public const string QueryDeleteUserRoleByIdRoles = @"Delete from UserRole where IdRole IN @IdRoles";

    public const string AllUser = "select * from [dbo].[User] where IsDeleted = 0 order by CreatedDate desc";
}