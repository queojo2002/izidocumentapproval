use [Htex_V2]

BEGIN TRY
    -- Tắt ràng buộc khóa ngoại tạm thời
    EXEC sp_msforeachtable 'ALTER TABLE ? NOCHECK CONSTRAINT ALL';

    DECLARE @TableName NVARCHAR(255);
    DECLARE @Sql NVARCHAR(MAX);

    DECLARE tb CURSOR FOR
    SELECT TABLE_SCHEMA + '.' + TABLE_NAME
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_TYPE = 'BASE TABLE'
          AND TABLE_NAME LIKE 'TB[_]%';

    OPEN tb;
    FETCH NEXT FROM tb INTO @TableName;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @Sql = N'DELETE FROM ' + @TableName + ';';
        PRINT 'Đang xóa dữ liệu trong bảng: ' + @TableName;
        EXEC (@Sql);

        -- Reset IDENTITY nếu có
        SET @Sql = N'IF EXISTS (SELECT 1 FROM sys.identity_columns WHERE OBJECT_ID = OBJECT_ID(''' + @TableName + ''')) ' +
                   N'DBCC CHECKIDENT(''' + @TableName + ''', RESEED, 0);';
        EXEC (@Sql);

        FETCH NEXT FROM tb INTO @TableName;
    END;

    CLOSE tb;
    DEALLOCATE tb;

    -- Bật lại ràng buộc khóa ngoại
    EXEC sp_msforeachtable 'ALTER TABLE ? WITH CHECK CHECK CONSTRAINT ALL';

    PRINT '✅ Hoàn tất xóa dữ liệu trong tất cả bảng có prefix TB_';
END TRY
BEGIN CATCH
    PRINT '❌ Có lỗi xảy ra: ' + @TableName + ERROR_MESSAGE();
END CATCH;


Delete FROM WorkflowHistory
DElete From WorkflowInstances
Delete From AppFileDynamic
Delete From AppLog
Delete From [Notification]