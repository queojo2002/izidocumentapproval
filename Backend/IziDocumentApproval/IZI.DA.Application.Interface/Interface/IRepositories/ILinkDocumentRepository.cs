using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Utilities.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Interface.Interface.IRepositories
{
    public interface ILinkDocumentRepository : IRepository<LinkDocumentDTO>
    {
        Task<TemplateApi<LinkDocumentDTO>> GetListLinkDocumentByIdDocumentAsync(int pageNumber, int pageSize, Guid idDocument);
    }
}
