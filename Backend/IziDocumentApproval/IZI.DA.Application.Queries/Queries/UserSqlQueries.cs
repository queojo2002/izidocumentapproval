namespace IZI.DA.Application.Queries.Queries;

public static class UserSqlQueries
{
    public const string AllUserAvailable =
        "select *from [dbo].[User] where IsDeleted = 0 and IsLocked = 0 order by CreatedDate desc";

    public const string UserById = "select * from [dbo].[User] where Id = @Id";
    public const string UserTypeMappingById = "select * from [dbo].[UserTypeMapping] where UserId = @UserId";
    public const string UserUnitMappingById = "select * from [dbo].[UserDepartmentMapping] where UserId = @UserId";
    public const string UserByIds = "select * from [dbo].[User] where Id IN @Ids";
    public const string UserByIdsUserType = "select * from [dbo].[User] where UserTypeId IN @UserTypeId";
    public const string GetUserTypeByUserId = @"
        SELECT b.*
        FROM [dbo].[UserTypeMapping] a
        INNER JOIN [dbo].[UserType] b ON a.UserTypeId = b.Id
        WHERE a.UserId = @UserId";

    public const string GetUserUnitByUserId = @"
        SELECT b.Id,
    b.UnitName,
    b.UnitCode,
    a.IsHeadCount
        FROM [dbo].[UserDepartmentMapping] a
        INNER JOIN [dbo].[Unit] b ON a.DepartmentId = b.Id
        WHERE a.UserId = @UserId";
    public const string GetUserUnitByUnitId = @"
        SELECT UserId
                  FROM [dbo].[UserDepartmentMapping]
                  WHERE DepartmentId = @DepartmentId";

    public const string AllUser = "select * from [dbo].[User] where IsDeleted = 0 order by CreatedDate desc";

    public const string InsertUser = @"INSERT INTO [dbo].[User]
                   ([Id]
                   ,[Fullname]
                   ,[BirthDay]
                   ,[Description]
                   ,[Password]
                   ,[Email]
                   ,[Phone]
                   ,[UserTypeId]
                   ,[Address]
                   ,[Status]
                   ,[CreatedDate]
                   ,[UserCode]
                   ,[UserName]
                   ,[IsLocked]
                   ,[IsDeleted]
                   ,[UnitId]
                   ,[IsActive]
                   ,[CreatedBy]
                   ,[ActiveCode]
                   ,[Avatar]
                   ,[RefreshToken]
                   ,[Salt]
                   ,[Positions]
                   ,[WorkflowMessage])
                     VALUES
                           (@Id
                           ,@Fullname
                           ,@BirthDay
                           ,@Description
                           ,@Password
                           ,LOWER(@Email)
                           ,@Phone
                           ,@UserTypeId
                           ,@Address
                           ,@Status
                           ,@CreatedDate
                           ,@UserCode
                           ,@UserName
                           ,@IsLocked
                           ,@IsDeleted
                           ,@UnitId
                           ,@IsActive
                           ,@CreatedBy
                           ,@ActiveCode
                           ,@Avatar
                           ,@RefreshToken
                           ,@Salt
                           ,@Positions
                           ,@WorkflowMessage)";

    public const string UpdateUser = @"UPDATE [dbo].[User] SET Fullname = @Fullname,
                                                Description = @Description,
                                                Phone = @Phone,
                                                Email = @Email,
                                                UserTypeId = @UserTypeId,
                                                Address = @Address,
                                                UnitId = @UnitId,
                                                Avatar = @Avatar,
                                                Positions = @Positions,
                                                BirthDay = @BirthDay,
                                                UserName = @UserName,
                                                WorkflowMessage = @WorkflowMessage
                                            WHERE Id = @Id";
    public const string InsertUserTypeMapping = @"
    INSERT INTO [dbo].[UserTypeMapping] (Id, UserId, UserTypeId)
    VALUES (@Id, @UserId, @UserTypeId)";

    public const string DeleteUserTypeMappingByUserId = @"
    DELETE FROM [dbo].[UserTypeMapping]
    WHERE UserId = @UserId";

    public const string InsertUserUnitMapping = @"
    INSERT INTO [dbo].[UserDepartmentMapping] (Id, DepartmentId, UserId, IsHeadCount, IsDeleted, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName)
    VALUES (@Id, @DepartmentId, @UserId, @IsHeadCount, @IsDeleted, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName)";

    public const string DeleteUserUnitMappingByUserId = @"
    DELETE FROM [dbo].[UserDepartmentMapping]
    WHERE UserId = @UserId";

    public const string DeleteUserUnitMappingByUnitId = @"
    DELETE FROM [dbo].[UserDepartmentMapping]
    WHERE DepartmentId = @DepartmentId";

    public const string DeleteUserByUnitId = @"
    DELETE FROM [dbo].[UserDepartmentMapping]
                  WHERE DepartmentId = @DepartmentId
                    AND UserId NOT IN @Ids";


    //public const string DeleteUser = @"Update [dbo].[User] set IsDeleted = 1, Email = (select CONCAT(Email,'/' ,Id) from [User] where Id = @Id) where Id = @Id";
    public const string DeleteUser = @"
    UPDATE [dbo].[User]
    SET IsDeleted = 1,
        Email = Email + '/' + CAST(Id AS VARCHAR(50))
    WHERE Id = @Id";

    public const string HideUser = "update [dbo].[User] set IsLocked = @IsLocked where Id In @Ids";

    public const string UserByEmail = "select * from [dbo].[User] where Email = @Email AND IsDeleted = 0";
    public const string UserByUserName = "select * from [dbo].[User] where UserName = @UserName AND IsDeleted = 0";

    public const string GetListUserByIdUnit = @"
    SELECT u.*
    FROM [dbo].[User] u
    INNER JOIN [dbo].[UserDepartmentMapping] udm ON u.Id = udm.UserId
    WHERE udm.DepartmentId = @DepartmentId";

    public const string GetListUnitByUserId = @" SELECT DepartmentId FROM [dbo].[UserDepartmentMapping] WHERE UserId = @UserId";

    public const string GetListUserByIdUnitParentAndChilldren = @"
    WITH ret AS(
        SELECT  *
        FROM    Unit
        WHERE   ID = @IdUnit
        UNION ALL
        SELECT  t.*
        FROM    Unit t INNER JOIN
                ret r ON t.ParentId = r.ID
    )

    Select * from [dbo].[User] u Where u.UnitId In (SELECT Id FROM ret) And IsDeleted = 0 Order by CreatedDate desc";

    public const string ActiveUser = "update [dbo].[User] set IsActive = 1 where Id = @Id";
    public const string UpdateCodeUser = "update [dbo].[User] set ActiveCode = @ActiveCode where Id = @Id";
    public const string UpdatePasswordUser = "update [dbo].[User] set Password = @Password where Id = @Id";
    public const string UpdateSaltUser = "update [dbo].[User] set Salt = @Salt where Id = @Id";
    public const string selectUserId = "SELECT * FROM [dbo].[WorkflowHistory]  WHERE IdUser IN @Id";
    public const string HasValidUser = @"SELECT 1
                          FROM [User] u
                          JOIN [UserRole] ur ON u.Id = ur.IdUser
                          WHERE u.UnitId = @UnitId AND ur.IdRole = @RoleId";
    public const string InsertUserDelete = @"INSERT INTO [dbo].[Deleted_User]
                   ([Id]
                   ,[Fullname]
                   ,[Description]
                   ,[Password]
                   ,[Email]
                   ,[Phone]
                   ,[UserTypeId]
                   ,[Address]
                   ,[Status]
                   ,[CreatedDate]
                   ,[UserCode]
                   ,[IsLocked]
                   ,[IsDeleted]
                   ,[UnitId]
                   ,[IsActive]
                   ,[CreatedBy]
                   ,[ActiveCode]
                   ,[Avatar]
                   ,[RefreshToken]
                   ,[Salt])
                     VALUES
                           (@Id
                           ,@Fullname
                           ,@Description
                           ,@Password
                           ,@Email
                           ,@Phone
                           ,@UserTypeId
                           ,@Address
                           ,@Status
                           ,@CreatedDate
                           ,@UserCode
                           ,@IsLocked
                           ,@IsDeleted
                           ,@UnitId
                           ,@IsActive
                           ,@CreatedBy
                           ,@ActiveCode
                           ,@Avatar,
                            @RefreshToken,
                            @Salt)";


    public const string IsUserDeletableQuery = @"
    SELECT 'UserRole' AS TableName WHERE EXISTS (
    SELECT 1 FROM UserRole WHERE IdUser = @Id
    )
    UNION ALL
    SELECT 'Analyst' WHERE EXISTS (
        SELECT 1 FROM Analyst WHERE CreatedBy = @Id
    )
    UNION ALL
    SELECT 'App' WHERE EXISTS (
        SELECT 1 FROM App WHERE CreatedBy = @Id
    )
    UNION ALL
    SELECT 'AppDepartmentMapping' WHERE EXISTS (
        SELECT 1 FROM AppDepartmentMapping WHERE CreatedById = @Id
    )
    UNION ALL
    SELECT 'AppLog' WHERE EXISTS (
        SELECT 1 FROM AppLog WHERE UserId = @Id
    )
    UNION ALL
    SELECT 'AppRoleMapping' WHERE EXISTS (
        SELECT 1 FROM AppRoleMapping WHERE CreatedById = @Id
    )
    UNION ALL
    SELECT 'MenuDepartmentMapping' WHERE EXISTS (
        SELECT 1 FROM MenuDepartmentMapping WHERE CreatedById = @Id
    )
    UNION ALL
    SELECT 'MenuRoleMapping' WHERE EXISTS (
        SELECT 1 FROM MenuRoleMapping WHERE CreatedById = @Id
    )
    UNION ALL
    SELECT 'Menus' WHERE EXISTS (
        SELECT 1 FROM Menus WHERE CreatedById = @Id
    )
    UNION ALL
    SELECT 'WorkflowInstances' WHERE EXISTS (
        SELECT 1 FROM WorkflowInstances WHERE CreatedById = @Id
    );";

    public const string GetListUserByRoleId = @"
    SELECT u.*
    FROM [dbo].[User] u
    INNER JOIN [dbo].[UserRole] ur ON ur.IdUser = u.Id
    INNER JOIN [dbo].[Role] r ON r.Id = ur.IdRole
    WHERE ur.IdRole = @IdRole AND u.IsDeleted = 0";
    public const string GetListUserByRoleIdAndUserId = @"
    SELECT u.*
    FROM [dbo].[User] u
    INNER JOIN [dbo].[UserRole] ur ON ur.IdUser = u.Id
    INNER JOIN [dbo].[UserDepartmentMapping] udm ON u.Id = udm.UserId
    INNER JOIN [dbo].[Role] r ON r.Id = ur.IdRole
    WHERE ur.IdRole = @IdRole AND udm.DepartmentId = @DepartmentId AND u.IsDeleted = 0";

}