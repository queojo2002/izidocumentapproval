using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface IAppForwardingRepository : IRepository<AppForwardingDTO>
    {
        Task<TemplateApi<AppForwarding>> GetAllByAppIdAsync(int pageNumber, int pageSize, Guid AppId, Guid idTableNew);
    }
}
