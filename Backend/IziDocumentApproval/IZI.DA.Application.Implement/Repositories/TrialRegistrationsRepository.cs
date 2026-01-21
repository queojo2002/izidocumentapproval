using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Implement.Services;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Core.Entities;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Threading.Channels;

namespace IZI.DA.Application.Implement.Repositories;

public class TrialRegistrationsRepository : ITrialRegistrationsRepository
{
    private readonly IConfiguration _configuration;
    private readonly IReferenceNumberService _referenceService;
    private readonly IAuditService _auditService;
    private readonly Channel<EmailMessage> _channel;
    private readonly string EMAIL_ADMIN = string.Empty;

    public TrialRegistrationsRepository(IConfiguration configuration, IReferenceNumberService referenceService, IAuditService auditService, Channel<EmailMessage> channel)
    {
        _configuration = configuration;
        _referenceService = referenceService;
        _auditService = auditService;
        _channel = channel;
        EMAIL_ADMIN = _configuration["EmailAdmin"]!;
    }

    public Task<bool> ExistsAsync(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<TrialRegistrationsDTO>> GetAllAsync(int pageNumber, int pageSize)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = (await connection.QueryAsync<TrialRegistrations>(TrialRegistrationSqlQueries.QueryGetAll)).ToList();

        return new Pagination().HandleGetAllRespond(pageNumber, pageSize, datas.Select(u => u.Adapt<TrialRegistrationsDTO>()), datas.Count);
    }

    public Task<TemplateApi<TrialRegistrationsDTO>> GetAllAvailable(int pageNumber, int pageSize)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<TrialRegistrationsDTO>> GetByIdAsync(Guid id)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();

        var datas = await connection.QueryFirstOrDefaultAsync<TrialRegistrations>(TrialRegistrationSqlQueries.QueryGetById, new { Id = id });

        return new Pagination().HandleGetByIdRespond(datas.Adapt<TrialRegistrationsDTO>());
    }

    public async Task<TemplateApi<TrialRegistrationsDTO>> InsertAsync(TrialRegistrationsDTO model, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();


        try
        {
            model.CreatedAt = DateTimeOffset.Now;
            await connection.ExecuteAsync(TrialRegistrationSqlQueries.QueryInsert, model, transaction: tran);

            tran.Commit();

            await _channel.Writer.WriteAsync(new EmailMessage
            {
                To = model.Email,
                Subject = $@"[IZIWORK] - Xác nhận đăng ký dùng thử đã được ghi nhận",
                Body = $@"
                        <div style=""font-family:Segoe UI, Helvetica, Arial, sans-serif; font-size:14px; line-height:1.6; color:#111;"">
                            <p>Kính gửi {model.LastName},</p>

                            <p>Hệ thống xin thông báo: Thông tin đăng ký dùng thử sản phẩm <strong>{model.Product}</strong> của Quý khách đã được <strong>ghi nhận thành công</strong> và <strong>đang chờ bộ phận phụ trách tiếp nhận</strong>.</p>

                            <p>
                                <strong>Trạng thái hiện tại:</strong> Chờ tiếp nhận<br/>
                                <strong>Thời điểm đăng ký:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}
                            </p>

                            <p>Bộ phận phụ trách của chúng tôi sẽ sớm tiếp nhận và liên hệ để hỗ trợ Quý khách trong quá trình trải nghiệm sản phẩm.</p>

                            <hr style=""border:none; border-top:1px solid #eee; margin:20px 0;""/>

                            <p style=""color:#666; font-size:12px;"">
                                Đây là email tự động từ hệ thống <strong>IZIWORK</strong>, vui lòng không trả lời trực tiếp email này.<br/>
                                Mọi thắc mắc xin vui lòng liên hệ bộ phận hỗ trợ của 
                                <strong>CÔNG TY CỔ PHẦN CÔNG NGHỆ IZIWORK</strong>.
                            </p>

                            <p style=""color:#666; font-size:12px; margin-top:10px;"">
                                <strong>Address:</strong> Số 222/30G Bùi Đình Túy, Phường 12, Quận Bình Thạnh, Thành phố Hồ Chí Minh<br/>
                                <strong>Hotline:</strong> 1900 535455<br/>
                                <strong>Email:</strong> info@iziwork.com.vn
                            </p>
                        </div>"
            });


            var directorEmail = EMAIL_ADMIN;
            var isEnterprise = model.BusinessType == 0; // 0 = Doanh nghiệp, 1 = HKD
            var entityLabel = isEnterprise ? "Tên công ty" : "Tên hộ kinh doanh";
            var idExtraLabel = isEnterprise ? "Mã số thuế" : "CCCD chủ hộ";
            var idExtraValue = isEnterprise ? (model.TaxCode ?? "-") : (model.CCCD ?? "-");

            await _channel.Writer.WriteAsync(new EmailMessage
            {
                To = directorEmail,
                Subject = $@"[IZIWORK] - Đăng ký dùng thử mới: {model.Product}",
                Body = $@"
                        <div style=""font-family:Segoe UI, Helvetica, Arial, sans-serif; font-size:14px; line-height:1.6; color:#111;"">
                            <p>Kính gửi Ban Giám đốc,</p>

                            <p>Hệ thống ghi nhận một <strong>đăng ký dùng thử</strong> mới cho sản phẩm <strong>{model.Product}</strong>. Thông tin tóm tắt như sau:</p>

                            <table cellpadding=""0"" cellspacing=""0"" style=""width:100%; border-collapse:collapse; font-size:14px;"">
                                <tr>
                                    <td style=""padding:6px 0; width:220px; color:#555;""><strong>Loại hình</strong></td>
                                    <td style=""padding:6px 0;"">{(isEnterprise ? "Doanh nghiệp" : "Hộ kinh doanh")}</td>
                                </tr>
                                <tr>
                                    <td style=""padding:6px 0; color:#555;""><strong>{entityLabel}</strong></td>
                                    <td style=""padding:6px 0;"">{(model.TenantName ?? "-")}</td>
                                </tr>
                                <tr>
                                    <td style=""padding:6px 0; color:#555;""><strong>{idExtraLabel}</strong></td>
                                    <td style=""padding:6px 0;"">{idExtraValue}</td>
                                </tr>
                                <tr>
                                    <td style=""padding:6px 0; color:#555;""><strong>Họ tên người liên hệ</strong></td>
                                    <td style=""padding:6px 0;"">{model.LastName} {model.FirstName}</td>
                                </tr>
                                <tr>
                                    <td style=""padding:6px 0; color:#555;""><strong>Email</strong></td>
                                    <td style=""padding:6px 0;"">{model.Email}</td>
                                </tr>
                                <tr>
                                    <td style=""padding:6px 0; color:#555;""><strong>Số điện thoại</strong></td>
                                    <td style=""padding:6px 0;"">{model.Phone}</td>
                                </tr>
                                <tr>
                                    <td style=""padding:6px 0; color:#555;""><strong>Vị trí công việc</strong></td>
                                    <td style=""padding:6px 0;"">{(model.JobPosition ?? "-")}</td>
                                </tr>
                                <tr>
                                    <td style=""padding:6px 0; color:#555;""><strong>Thời điểm đăng ký</strong></td>
                                    <td style=""padding:6px 0;"">{DateTime.Now:dd/MM/yyyy HH:mm:ss}</td>
                                </tr>
                                <tr>
                                    <td style=""padding:6px 0; color:#555;""><strong>Trạng thái</strong></td>
                                    <td style=""padding:6px 0;"">Chờ tiếp nhận</td>
                                </tr>
                            </table>

                            <hr style=""border:none; border-top:1px solid #eee; margin:20px 0;""/>

                            <p style=""color:#666; font-size:12px;"">
                                Đây là email tự động từ hệ thống <strong>IZIWORK</strong>, vui lòng không trả lời trực tiếp email này.<br/>
                                Mọi thắc mắc xin vui lòng liên hệ bộ phận hỗ trợ của 
                                <strong>CÔNG TY CỔ PHẦN CÔNG NGHỆ IZIWORK</strong>.
                            </p>

                            <p style=""color:#666; font-size:12px; margin-top:10px;"">
                                <strong>Address:</strong> Số 222/30G Bùi Đình Túy, Phường 12, Quận Bình Thạnh, Thành phố Hồ Chí Minh<br/>
                                <strong>Hotline:</strong> 1900 535455<br/>
                                <strong>Email:</strong> info@iziwork.com.vn
                            </p>
                        </div>"
            });


            return new TemplateApi<TrialRegistrationsDTO>(null, null, "Thông tin đăng ký dùng thử đã được tiếp nhận thành công.", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TrialRegistrationsDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

    public Task<TemplateApi<TrialRegistrationsDTO>> RemoveListAsync(List<Guid> ids, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public Task<TemplateApi<TrialRegistrationsDTO>> UpdateAsync(TrialRegistrationsDTO model, Guid idUserCurrent, string fullName)
    {
        throw new NotImplementedException();
    }

    public async Task<TemplateApi<TrialRegistrationsDTO>> UpdateByIdAsync(Guid id, Guid idUserCurrent, string fullName)
    {
        using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
        connection.Open();
        using var tran = connection.BeginTransaction();

        try
        {
            var data = await connection.QueryFirstOrDefaultAsync<TrialRegistrations>(TrialRegistrationSqlQueries.QueryGetById, new { Id = id });

            if (data == null)
            {
                tran.Rollback();
                return new TemplateApi<TrialRegistrationsDTO>(null, null, "Dữ liệu không tồn tại!", false, 0, 0, 0, 0);
            }

            await connection.ExecuteAsync(TrialRegistrationSqlQueries.QueryUpdate, data, transaction: tran);



            tran.Commit();
            return new TemplateApi<TrialRegistrationsDTO>(null, null, "Thao tác thành công!", true, 0, 0, 0, 0);
        }
        catch (Exception ex)
        {
            tran.Rollback();
            return new TemplateApi<TrialRegistrationsDTO>(null, null, ex.Message, false, 0, 0, 0, 0);
        }
        finally
        {
            connection.Close();
        }
    }

}

