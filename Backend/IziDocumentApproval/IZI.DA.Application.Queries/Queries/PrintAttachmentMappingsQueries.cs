using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IZI.DA.Application.Queries.Queries
{
    public class PrintAttachmentMappingsQueries
    {
        public const string QueryGetByAppId = @"
                                                    SELECT 
                                                        tam.Id,
                                                        tam.AppId,
                                                        tam.AttachmentFileId,
                                                        af.FileName,
                                                        af.FileDisplayName,
                                                        af.FileUniqueName,
                                                        af.Size,
                                                        af.Type AS ContentType,
                                                        af.Extension
                                                    FROM 
                                                        PrintAttachmentMappings tam
                                                    INNER JOIN 
                                                        AttachmentFiles af ON tam.AttachmentFileId = af.Id
                                                    WHERE 
                                                        tam.AppId = @AppId
                                                    ORDER BY 
                                                        tam.Created DESC;";

        public const string QueryInsert = @"
        INSERT INTO PrintAttachmentMappings (Id, AppId, AttachmentFileId, Type, Created, Modified, CreatedById, ModifiedById, CreatedBy, ModifiedBy, CreatedByFullName, ModifiedByFullName)
        VALUES (@Id, @AppId, @AttachmentFileId, @Type, @Created, @Modified, @CreatedById, @ModifiedById, @CreatedBy, @ModifiedBy, @CreatedByFullName, @ModifiedByFullName);";

        public const string QueryDelete = @"Delete From PrintAttachmentMappings Where Id = @Id";
    }
}
