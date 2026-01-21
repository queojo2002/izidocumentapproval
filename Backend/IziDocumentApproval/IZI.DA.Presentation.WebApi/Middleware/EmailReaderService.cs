using Dapper;
using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Interface.Interface.Services;
using IZI.DA.Application.Queries.Queries;
using IZI.DA.Domain.Core.Entities;
using IZI.DA.Presentation.WebApi.Middleware;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using Microsoft.Data.SqlClient;
using MimeKit;
using System.Data;
using System.Net.Http.Headers;
public class EmailReaderService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ScheduledReportService> _logger;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;
    private string _uploadedFilesFolder = null;
    private readonly IAuditService _auditService;

    public EmailReaderService(IServiceProvider serviceProvider, IConfiguration configuration, IUnitOfWork unitOfWork, IEmailService emailService, ILogger<ScheduledReportService> logger, IWebHostEnvironment env, IAuditService auditService)
    {
        _emailService = emailService;
        _logger = logger;
        _unitOfWork = unitOfWork;
        _auditService = auditService;
        _configuration = configuration;
        _serviceProvider = serviceProvider;
        _uploadedFilesFolder = Path.Combine(env.ContentRootPath, "Attachments");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await ReadEmails();
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }

    private async Task ReadEmails()
    {
        try
        {
            using var client = new ImapClient();
            using IDbConnection connection = new SqlConnection(_configuration.GetConnectionString("DBConnection"));
            connection.Open();
            using var tran = connection.BeginTransaction();
            await client.ConnectAsync(_configuration["Smtp:Imaps_Host"], int.Parse(_configuration["Smtp:Imaps_Port"]), SecureSocketOptions.SslOnConnect);
            await client.AuthenticateAsync(_configuration["Smtp:Username"], _configuration["Smtp:Password"]);
            var idUserCurrent = Guid.Parse("A47469CC-DE34-40BC-A6D4-8E301EB43709");
            var nameUserCurrent = "Administrator";

            var inbox = client.Inbox;
            await inbox.OpenAsync(FolderAccess.ReadWrite);


            var keywordList = (await connection.QueryAsync<CategoryItem>(CategoryItemSqlQueries.QueryGetByCategoryId, new { CategoryId = "0B51B83F-E12D-4618-8432-8F98BAD674D7" }, transaction: tran)).ToList();
            var words = keywordList.Select(x => x.Value).ToList();

            SearchQuery query = SearchQuery.NotSeen.And(SearchQuery.DeliveredAfter(DateTime.UtcNow.AddDays(-3))); ;

            var uids = await inbox.SearchAsync(query);
            var messages = new List<(UniqueId Uid, MimeMessage Message)>();

            foreach (var uid in uids)
            {
                var message = await inbox.GetMessageAsync(uid);
                messages.Add((uid, message));
            }


            var matchedMessages = messages
    .Where(m => words.Any(w => (m.Message.Subject ?? "").ToLower().Contains(w.ToLower())))
    .ToList();


            //var uids = await inbox.SearchAsync(SearchQuery.NotSeen.And(SearchQuery.SubjectContains("0B51B83F-E12D-4618-8432-8F98BAD674D7")));

            if (matchedMessages.Count == 0)
            {
                Console.WriteLine("Không có email mới.");
                await client.DisconnectAsync(true);
                return;
            }

            foreach (var (uid, msg) in matchedMessages)
            {

                //var msg = await inbox.GetMessageAsync(uid);
                var formFiles = new List<IFormFile>();

                foreach (var attachment in msg.Attachments)
                {
                    var fileName = attachment.ContentDisposition?.FileName ?? attachment.ContentType.Name;

                    using (var stream = new MemoryStream())
                    {

                        if (attachment is MimePart mimePart)
                            await mimePart.Content.DecodeToAsync(stream);
                        else if (attachment is MessagePart rfc822)
                            rfc822.Message.WriteTo(stream);


                        var fileStream = new MemoryStream(stream.ToArray());
                        var formFile = new FormFile(fileStream, 0, fileStream.Length, "file", fileName)
                        {
                            Headers = new HeaderDictionary(),
                            ContentType = attachment.ContentType.MimeType ?? "application/octet-stream",
                            ContentDisposition = new ContentDispositionHeaderValue("form-data")
                            {
                                FileName = fileName
                            }.ToString()
                        };

                        formFiles.Add(formFile);
                    }
                }
                var AttachmentFile = await UploadFile(formFiles, idUserCurrent, nameUserCurrent);
                List<Guid> AttachmentFileIds = AttachmentFile;
                var subject = msg.Subject ?? "";
                var from = msg.From.Mailboxes.FirstOrDefault()?.Address ?? "";
                var body = (msg.TextBody ?? msg.HtmlBody ?? "") + "\n" + "**** Đến từ email: " + msg.From.Mailboxes.FirstOrDefault()?.Address + " ****";



                var user = _unitOfWork.User.GetByIdAsync(idUserCurrent).Result;

                var documentDto = new DocumentsIncomingTextDTO();

                documentDto.Id = Guid.NewGuid();
                documentDto.IsDeleted = false;
                documentDto.Status = "1";
                documentDto.CreatedBy = user?.Payload?.Email;
                documentDto.Created = DateTime.Now;
                documentDto.Modified = DateTime.Now;

                documentDto.Name = subject;
                documentDto.ArrivalDate = msg.Date.DateTime;
                documentDto.ContactInformation = msg.From.Mailboxes.FirstOrDefault()?.Address;
                documentDto.CreatedByFullName = nameUserCurrent;
                documentDto.SendingDepartmentCode = null;
                documentDto.SendingDepartmentName = null;
                documentDto.CreatedById = idUserCurrent;
                documentDto.DocumentDate = DateTime.Now;
                documentDto.Description = body;
                documentDto.AttachmentFileIds = AttachmentFileIds;



                var result = await _unitOfWork.DocumentsIncomingText.InsertAsync(documentDto, idUserCurrent, nameUserCurrent);

                //Đánh dấu mail là đã đọc if you quant
                await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true);

            }

            await client.DisconnectAsync(true);
            tran.Commit();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Lỗi khi đọc email");
            Console.WriteLine($"❌ Lỗi: {ex.Message}");
        }
    }
    private async Task<List<Guid>> UploadFile(List<IFormFile> files, Guid idUserCurrent, string nameUserCurrent)
    {
        var fileIds = new List<Guid>();

        try
        {
            foreach (var file in files)
            {
                if (file.Length <= 0) continue;

                var fileName = ContentDispositionHeaderValue
                                .Parse(file.ContentDisposition)
                                .FileName!
                                .Trim('"');

                string originalFileName = fileName;
                string fileUniqueName = $"{Path.GetFileNameWithoutExtension(originalFileName)}_{Guid.NewGuid()}{Path.GetExtension(originalFileName)}";
                string filePath = Path.Combine(_uploadedFilesFolder, fileUniqueName);

                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var attachmentFileDTO = new AttachmentFileDTO
                {
                    Id = Guid.NewGuid(),
                    FileName = originalFileName,
                    Extension = Path.GetExtension(originalFileName),
                    FileDisplayName = originalFileName,
                    FileUniqueName = fileUniqueName,
                    Size = (int)Math.Ceiling(file.Length / 1024.0),
                    Type = file.ContentType
                };

                var result = await _unitOfWork.AttachmentFile.InsertAsync(attachmentFileDTO, idUserCurrent, nameUserCurrent);

                if (result.Success)
                    fileIds.Add(attachmentFileDTO.Id);
            }

            return fileIds;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Upload file error");
            throw;
        }
    }

}
