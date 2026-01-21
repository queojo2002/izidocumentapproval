using IZI.DA.Domain.Core.Entities;

namespace IZI.DA.Application.Interface.Interface.IServices;

public interface IAuditService
{
    Task SetAuditFields(object entity, Guid userId, bool isNew = true);
    void ApplyAuditFieldsFromUser(object entity, User user, bool isNew = true);
    List<string> GetChanges<T>(T oldData, T newData);
}

