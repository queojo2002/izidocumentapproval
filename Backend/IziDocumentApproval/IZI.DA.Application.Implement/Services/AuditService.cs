using Dapper;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Domain.Core.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Reflection;

namespace IZI.DA.Application.Implement.Services;

public class AuditService : IAuditService
{
    private readonly string _connectionString;

    public AuditService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DBConnection")!;
    }

    public async Task SetAuditFields(object entity, Guid userId, bool isNew = true)
    {
        using IDbConnection connection = new SqlConnection(_connectionString);

        var user = await connection.QueryFirstOrDefaultAsync<User>(UserSqlQueries.UserById, new { Id = userId });

        if (user == null) throw new Exception($"Không tìm thấy user với Id = {userId}");

        var now = DateTimeOffset.Now;

        var type = entity.GetType();

        if (isNew)
        {
            SetProperty(type, entity, "Created", now);
            SetProperty(type, entity, "CreatedById", user.Id);
            SetProperty(type, entity, "CreatedBy", user.Email);
            SetProperty(type, entity, "CreatedByFullName", user.FullName!);
        }

        SetProperty(type, entity, "Modified", now);
        SetProperty(type, entity, "ModifiedById", user.Id);
        SetProperty(type, entity, "ModifiedBy", user.Email);
        SetProperty(type, entity, "ModifiedByFullName", user.FullName!);
    }

    public void ApplyAuditFieldsFromUser(object entity, User user, bool isNew = true)
    {
        var now = DateTimeOffset.Now;

        var type = entity.GetType();

        if (isNew)
        {
            SetProperty(type, entity, "Created", now);
            SetProperty(type, entity, "CreatedById", user.Id);
            SetProperty(type, entity, "CreatedBy", user.Email);
            SetProperty(type, entity, "CreatedByFullName", user.FullName!);
        }

        SetProperty(type, entity, "Modified", now);
        SetProperty(type, entity, "ModifiedById", user.Id);
        SetProperty(type, entity, "ModifiedBy", user.Email);
        SetProperty(type, entity, "ModifiedByFullName", user.FullName!);
    }

    private void SetProperty(Type type, object entity, string propertyName, object value)
    {
        var prop = type.GetProperty(propertyName);
        if (prop != null && prop.CanWrite)
        {
            prop.SetValue(entity, value);
        }
    }

    public List<string> GetChanges<T>(T oldData, T newData)
    {
        var changes = new List<string>();

        if (oldData == null || newData == null)
            return changes;

        var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

        foreach (var prop in properties)
        {
            if (prop.Name is "Created" or "Modified" or "CreatedBy" or "ModifiedBy"
                or "CreatedById" or "ModifiedById"
                or "CreatedByFullName" or "ModifiedByFullName")
                continue;

            var oldValue = prop.GetValue(oldData);
            var newValue = prop.GetValue(newData);

            // So sánh
            bool isChanged =
                (oldValue == null && newValue != null) ||
                (oldValue != null && newValue == null) ||
                (oldValue != null && !oldValue.Equals(newValue));

            if (isChanged)
            {
                string oldText = oldValue == null ? "null" : oldValue.ToString();
                string newText = newValue == null ? "null" : newValue.ToString();
                string displayName = GetFriendlyPropertyName(prop.Name);

                changes.Add($"{displayName}: '{oldText}' ➜ '{newText}'");
            }
        }

        return changes;
    }

    private string GetFriendlyPropertyName(string propName)
    {
        return propName switch
        {
            "Name" => "Tên",
            "ShortName" => "Tên viết tắt",
            "Description" => "Mô tả",
            "Status" => "Trạng thái",
            "Address" => "Địa chỉ",
            "Email" => "Email liên hệ",
            "PhoneNumber" => "Số điện thoại",
            _ => propName
        };
    }


}

