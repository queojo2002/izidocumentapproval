using IZI.DA.Application.Utilities.Utils;

namespace IZI.DA.Application.Interface;

// IReadOnlyRepository.cs - Read
public interface IReadOnlyRepository<T> where T : class
{
    Task<TemplateApi<T>> GetAllAsync(int pageNumber, int pageSize);
    Task<TemplateApi<T>> GetByIdAsync(Guid id);
    Task<TemplateApi<T>> GetAllAvailable(int pageNumber, int pageSize);
    Task<bool> ExistsAsync(Guid id);
}

// ICreatableRepository.cs - Create
public interface ICreatableRepository<T> where T : class
{
    Task<TemplateApi<T>> InsertAsync(T model, Guid idUserCurrent, string fullName);
}

// IUpdatableRepository.cs - Update
public interface IUpdatableRepository<T> where T : class
{
    Task<TemplateApi<T>> UpdateAsync(T model, Guid idUserCurrent, string fullName);
}

// IDeletableRepository.cs - Delete
public interface IDeletableRepository<T> where T : class
{
    Task<TemplateApi<T>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName);
}

// IRepository.cs
public interface IRepository<T> : IReadOnlyRepository<T>, ICreatableRepository<T>, IUpdatableRepository<T>, IDeletableRepository<T> where T : class
{

}

