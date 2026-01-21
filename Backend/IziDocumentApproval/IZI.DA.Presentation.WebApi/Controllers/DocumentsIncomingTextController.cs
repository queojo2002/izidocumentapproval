using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Constans;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Document;
using IZI.DA.Presentation.Validation.Models.LinkDocument;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using MigraDocCore.DocumentObjectModel;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;



namespace IZI.DA.Presentation.WebApi.Controllers;

[Route("api/v1/Document")]
[ApiController]
public class DocumentsIncomingTextController : ControllerBase
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DocumentsIncomingTextController> _logger;
    private readonly IAuditService _auditService;
    private readonly string TEMPLATE_PATH;
    private readonly IConfiguration _configuration;

    public DocumentsIncomingTextController(IUnitOfWork unitOfWork, ILogger<DocumentsIncomingTextController> logger, IAuditService auditService, IWebHostEnvironment env, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        _auditService = auditService;
        TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "word", "Incoming.docx");
        _configuration = configuration;
    }

    [HttpGet("getListAllDocument")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListAllDocument(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var datas = await _unitOfWork.DocumentsIncomingText.GetAllAsync(pageNumber, pageSize);

        return Ok(datas);
    }


    [HttpGet("getListDocumentIncomingText")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetListDocumentIncomingText(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var datas = await _unitOfWork.DocumentsIncomingText.GetAllAsync(pageNumber, pageSize, idUserCurrent);

        var filteredData = await _unitOfWork.DocumentsOutgoingText.FilterAndSortDataAsync(datas.ListPayload!, idUserCurrent);

        return Ok(filteredData);
    }

    [HttpGet("getListReceivingDepartmentDocument")]
    public async Task<IActionResult> GetListReceivingDepartmentDocument(Guid idDocument, int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.ReceivingDepartmentDocument.GetByIdDocumentAsync(idDocument, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getAttachmentFileByIdDocument")]
    public async Task<IActionResult> GetAttachmentFileByIdDocument(Guid idDocument, int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.ReceivingDepartmentDocument.GetAttachmentFileByIdDocumentAsync(idDocument, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("generateNewReferenceNumber")]
    public async Task<IActionResult> GenerateNewReferenceNumber(string name)
    {
        var newNumber = await _unitOfWork.DocumentsIncomingText.GenerateNewReferenceNumber(name ?? "");
        _logger.LogInformation("Thành công : {message}", newNumber);
        return Ok(newNumber);
    }

    [HttpGet("getListDocumentAvailable")]
    public async Task<IActionResult> GetListDocumentAvailable(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.DocumentsIncomingText.GetAllAvailable(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }
    [HttpGet("getAllPartnerByDocumentId")]
    public async Task<IActionResult> GetAllPartnerByDocumentId(int pageNumber, int pageSize, Guid documentId)
    {

        var datas = await _unitOfWork.DocumentsIncomingText.GetAllPartnerByDocumentIdAsync(pageNumber, pageSize, documentId);

        return Ok(datas);
    }
    [HttpGet("getAllHandleByDocumentId")]
    public async Task<IActionResult> GetAllHandleByDocumentId(int pageNumber, int pageSize, Guid documentId)
    {

        var datas = await _unitOfWork.Handler.GetAllByDocumentIdAsync(pageNumber, pageSize, documentId);

        return Ok(datas);
    }
    [HttpGet("getDocumentById")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> GetDocumentById(Guid id)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var document = await _unitOfWork.DocumentsIncomingText.GetByIdAsync(id);
        var internalText = await _unitOfWork.DocumentsInternalText.GetByIdAsync(id);

        object? result = null;

        if (document.Payload != null)
        {
            var list = new List<dynamic> { document.Payload };

            var filtered = await _unitOfWork.DocumentsOutgoingText.FilterAndSortDataAsync(list, idUserCurrent);

            if (filtered.ListPayload != null && filtered.ListPayload.Count() > 0)
            {
                result = filtered.ListPayload.FirstOrDefault();
            }
            else
            {
                return Ok(new TemplateApi<object>(null, null, "Bạn không có quyền truy cập văn bản này!", false, 0, 0, 0, 0));
            }

        }
        else if (internalText.Payload != null)
        {
            var list = new List<dynamic> { internalText.Payload };

            var filtered = await _unitOfWork.DocumentsOutgoingText.FilterAndSortDataAsync(list, idUserCurrent);

            if (filtered.ListPayload != null && filtered.ListPayload.Any())
            {
                dynamic first = filtered.ListPayload.FirstOrDefault();

                first.Type = StatusConst.Document.DOCUMENT_INTERNAL;

                result = first;
            }
            else
            {
                return Ok(new TemplateApi<object>(null, null, "Bạn không có quyền truy cập văn bản này!", false, 0, 0, 0, 0));
            }
        }
        else
        {
            return Ok(new TemplateApi<object>(null, null, "Bạn không có quyền truy cập văn bản này!", false, 0, 0, 0, 0));
        }


        return Ok(new TemplateApi<object>(result, null, "Lấy dữ liệu thành công!", true, 0, 0, 1, 1));
    }

    [HttpPost("insertDocumentIncomingText")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertDocumentIncomingText(DocumentsIncomingTextModel documentModel)
    {
        try
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var DocumentsIncomingTextDTO = documentModel.Adapt<DocumentsIncomingTextDTO>();

            DocumentsIncomingTextDTO.Id = Guid.NewGuid();
            DocumentsIncomingTextDTO.IsDeleted = false;
            if (string.IsNullOrEmpty(DocumentsIncomingTextDTO.Name))
            {
                return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Vui lòng nhập tên văn bản!", false, 0, 0, 0, 0));
            }


            var result = await _unitOfWork.DocumentsIncomingText.InsertAsync(DocumentsIncomingTextDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError("Lỗi: {message}", ex.Message);
            return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, ex.Message, false, 0, 0, 0, 0));
        }
    }

    [HttpPut("updateDocumentIncomingText")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateDocumentIncomingText(DocumentsIncomingTextModel documentModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var listDocumentForwarding = await _unitOfWork.DocumentForwarding.GetAllByDocumentIdAsync(0, 0, documentModel.Id);
        var listHandle = await _unitOfWork.Handler.GetAllByDocumentIdAsync(0, 0, documentModel.Id);
        if (listHandle?.ListPayload != null && !listHandle.ListPayload.Any(x => x.ToUserId == idUserCurrent))
        {
            if (listDocumentForwarding?.ListPayload != null && listDocumentForwarding.ListPayload.Any(x => x.ToUserId == idUserCurrent))
            {
                return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Người dùng không có quyền chỉnh sửa!", false, 0, 0, 0, 0));
            }
        }

        var user = await _unitOfWork.User.GetByIdAsync(idUserCurrent);

        if (user == null || user.Payload == null)
        {
            return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Người dùng không tồn tại!", false, 0, 0, 0, 0));
        }
        //foreach(var item in documentModel.ListUserDocumentForwarding)
        //{
        //    if(item == idUserCurrent)
        //    {
        //        return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Không được thêm mình là người theo giỏi!", false, 0, 0, 0, 0));
        //    }
        //}

        var DocumentsIncomingTextDTO = documentModel.Adapt<DocumentsIncomingTextDTO>();


        if (string.IsNullOrEmpty(DocumentsIncomingTextDTO.Name))
        {
            return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Vui lòng nhập tên văn bản!", false, 0, 0, 0, 0));
        }

        var result = await _unitOfWork.DocumentsIncomingText.UpdateAsync(DocumentsIncomingTextDTO, idUserCurrent, nameUserCurrent);
        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }


    [HttpDelete("deleteDocument")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteDocument(List<Guid> idDocument)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        foreach (var item in idDocument)
        {
            var listDocumentForwarding = await _unitOfWork.DocumentForwarding.GetAllByDocumentIdAsync(0, 0, item);
            var check = listDocumentForwarding?.ListPayload?.Where(x => x.Type == 1);
            if (check.Count() > 0)
            {
                return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Văn bản đã được chuyển tiếp không thể xóa!", false, 0, 0, 0, 0));
            }
        }

        var result = await _unitOfWork.DocumentsIncomingText.RemoveListAsync(idDocument, idUserCurrent, nameUserCurrent);
        return Ok(result);
    }


    [HttpPost("insertLinkDocument")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertLinkDocument(LinkDocumentModel linkDocument)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        var linkDocumentDTO = new LinkDocumentDTO
        {
            Id = Guid.NewGuid(),
            DocumentId = linkDocument.DocumentId,
            ReferenceDocumentIds = linkDocument.ReferenceDocumentIds != null
            ? System.Text.Json.JsonSerializer.Serialize(linkDocument.ReferenceDocumentIds)
            : null,
            CreatedDate = DateTime.Now
        };

        var result = await _unitOfWork.LinkDocument.InsertAsync(linkDocumentDTO, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }


    [HttpGet("getListLinkDocumentByIdDocument")]
    public async Task<IActionResult> GetListLinkDocumentByIdDocument(int pageNumber, int pageSize, Guid idDocument)
    {
        var templateApi = await _unitOfWork.LinkDocument.GetListLinkDocumentByIdDocumentAsync(pageNumber, pageSize, idDocument);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }


    [HttpPost("searchDocument")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> SearchDocument(SearchDocumentRequest request)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var result = await _unitOfWork.DocumentsIncomingText.SearchDocument(request, idUserCurrent);
        var filteredData = await _unitOfWork.DocumentsOutgoingText.FilterAndSortDataAsync(result.Payload!, idUserCurrent);
        return Ok(filteredData);

    }

    [HttpGet("exportWord")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> ExportFile(Guid id, string type)
    {
        if (string.IsNullOrEmpty(type))
            type = "word";

        TemplateApi<string> result;
        string exportFileName;


        if (type.ToLower() == "pdf")
        {
            var dict = await _unitOfWork.DocumentsIncomingText.ExportPdfAsync(id);

            if (dict == null || dict.Count == 0)
                return BadRequest("Không lấy được dữ liệu xuất PDF!");

            var company = await _unitOfWork.GeneralInformation.GetByIdAsync();
            var doc = new MigraDocCore.DocumentObjectModel.Document();

            doc.DefaultPageSetup.LeftMargin = "2cm";
            doc.DefaultPageSetup.RightMargin = "2cm";
            doc.DefaultPageSetup.TopMargin = "2cm";

            var section = doc.AddSection();

            // ===== HEADER TABLE =====
            var tableHeader = section.AddTable();
            tableHeader.Borders.Width = 0;
            tableHeader.AddColumn("7cm");
            tableHeader.AddColumn("9cm");
            var row = tableHeader.AddRow();

            // LEFT (Company)
            var left = row.Cells[0].AddParagraph();
            left.AddFormattedText(company.Payload.OrganizationName, TextFormat.Bold);
            left.Format.Alignment = ParagraphAlignment.Center;
            left.Format.Font.Size = 12;

            // RIGHT (Quốc hiệu)
            var right = row.Cells[1].AddParagraph();
            right.AddFormattedText("CỘNG HOÀ XÃ HỘI CHỦ NGHĨA VIỆT NAM", TextFormat.Bold);
            right.AddLineBreak();
            right.AddText("Độc lập - Tự do - Hạnh phúc");
            right.Format.Alignment = ParagraphAlignment.Center;
            right.Format.Font.Size = 12;

            section.AddParagraph().Format.SpaceAfter = "0.4cm";

            // ===== TITLE =====
            var title = section.AddParagraph();
            title.AddFormattedText(dict["ten_van_ban"].ToString(), TextFormat.Bold);
            title.Format.Alignment = ParagraphAlignment.Center;
            title.Format.Font.Size = 13;
            title.Format.SpaceAfter = Unit.FromCentimeter(0.5);

            // Helper
            void AddLine(string label, object value)
            {
                var p = section.AddParagraph();
                p.AddFormattedText(label + ": ", TextFormat.Bold);
                p.AddText(value?.ToString() ?? "");
                p.Format.SpaceAfter = Unit.FromPoint(4);
            }

            // ===== ALL FIELDS =====
            AddLine("Loại văn bản", dict["loai_van_ban"]);
            AddLine("Mức độ quan trọng, khẩn cấp", dict["muc_do_khan_cap"]);
            AddLine("Ngày trên văn bản", dict["ngay_tren_van_ban"]);
            AddLine("Thời hạn yêu cầu", dict["thoi_han_yeu_cau"]);
            AddLine("Thông tin liên hệ", dict["thong_tin_lien_he"]);
            AddLine("Tình trạng", dict["tinh_trang"]);
            AddLine("Hạn xử lý", dict["han_xu_ly"]);
            AddLine("Kết quả xử lý", dict["ket_qua_xu_ly"]);
            AddLine("Hình thức văn bản", dict["hinh_thuc_van_ban"]);
            AddLine("Mức độ bảo mật", dict["muc_do_bao_mat"]);
            AddLine("Sổ đăng ký", dict["so_dang_ky"]);
            AddLine("Ngày đến", dict["ngay_den"]);
            AddLine("Số đến", dict["so_den"]);
            AddLine("Bản bộ", dict["ban_bo"]);
            AddLine("Hồ sơ", dict["ho_so"]);
            AddLine("Số trang", dict["so_trang"]);
            AddLine("Người liên quan", dict["nguoi_lien_quan"]);
            AddLine("Mô tả", dict["mo_ta"]);
            AddLine("Số tham chiếu", dict["so_tham_chieu"]);
            AddLine("Nơi gửi", null);

            var docxTable = dict["table_noi_gui"] as Xceed.Document.NET.Table;


            var migTable = section.AddTable();
            migTable.Borders.Width = 0.75;


            migTable.AddColumn(Unit.FromCentimeter(4));
            migTable.AddColumn(Unit.FromCentimeter(4));
            migTable.AddColumn(Unit.FromCentimeter(6));
            migTable.AddColumn(Unit.FromCentimeter(3));

            var header = migTable.AddRow();
            header.Shading.Color = Colors.LightGray;
            header.Cells[0].AddParagraph("Tên đối tác");
            header.Cells[1].AddParagraph("Địa chỉ");
            header.Cells[2].AddParagraph("Email");
            header.Cells[3].AddParagraph("SĐT");



            foreach (var r in docxTable.Rows.Skip(1))
            {
                var rowx = migTable.AddRow();
                rowx.Cells[0].AddParagraph(r.Cells[0].Paragraphs[0].Text);
                rowx.Cells[1].AddParagraph(r.Cells[1].Paragraphs[0].Text);
                rowx.Cells[2].AddParagraph(r.Cells[2].Paragraphs[0].Text);
                rowx.Cells[3].AddParagraph(r.Cells[3].Paragraphs[0].Text);
            }

            // ========== CHÈN CHỮ KÝ ==========

            var listSignatures = await _unitOfWork.DocumentsIncomingText.GetSignaturesAsync(id);


            // ===== PDF RENDER =====
            var pdfRenderer = new MigraDocCore.Rendering.PdfDocumentRenderer(true)
            {
                Document = doc
            };
            pdfRenderer.RenderDocument();


            var pdf = pdfRenderer.PdfDocument;
            int lastPage = pdf.PageCount - 1;
            double posY = 700;

            int count = listSignatures.Count;
            if (count == 1)
            {
                // 1 chữ ký → căn phải
                var sign = listSignatures[0];
                byte[] bytess = Convert.FromBase64String(sign.signatureBase64);
                using var stream = new MemoryStream(bytess);

                double pageWidth = pdf.Pages[lastPage].Width;
                double x = pageWidth - 150;
                AddSignatureToPdf(pdf, lastPage, stream, x, posY, sign.fullName);
            }
            else if (count > 1)
            {
                // 2 chữ ký trở lên → chia đều
                double pageWidth = pdf.Pages[lastPage].Width;
                double spacing = pageWidth / (count + 1); // chia đều
                double startX = spacing;

                for (int i = 0; i < count; i++)
                {
                    var sign = listSignatures[i];
                    if (string.IsNullOrEmpty(sign.signatureBase64))
                        continue;

                    byte[] bytess = Convert.FromBase64String(sign.signatureBase64);
                    using var stream = new MemoryStream(bytess);

                    double x = startX + i * spacing - 60;
                    AddSignatureToPdf(pdf, lastPage, stream, x, posY, sign.fullName);
                }
            }


            using var memory = new MemoryStream();
            pdfRenderer.PdfDocument.Save(memory, false);
            var bytes = memory.ToArray();

            return File(
                bytes,
                "application/pdf",
                $"Van_Ban_Den_{id}.pdf"
            );
        }
        else
        {
            result = await _unitOfWork.DocumentsIncomingText.ExportWordAsync(id, TEMPLATE_PATH);

            if (!result.Success || string.IsNullOrEmpty(result.Payload))
                return BadRequest(result.Message ?? "Không tạo được file Word!");

            byte[] fileBytes;
            try
            {
                fileBytes = Convert.FromBase64String(result.Payload);
            }
            catch
            {
                return BadRequest("File Word trả về không hợp lệ (không phải Base64).");
            }

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                $"Van_Ban_den_{id}.docx"
            );
        }
    }

    private void AddSignatureToPdf(PdfDocument pdf, int pageNumber, Stream imageStream, double x, double posY, string signerName)
    {

        double y = posY;

        double width = 120;

        imageStream.Position = 0;
        var page = pdf.Pages[pageNumber];
        using var gfx = XGraphics.FromPdfPage(page);
        using var img = XImage.FromStream(() => imageStream);

        if (img.PixelWidth == 0 || img.PixelHeight == 0)
            return;

        double ratio = (double)img.PixelHeight / img.PixelWidth;
        double height = width * ratio;

        gfx.DrawImage(img, x, y, width, height);
        var font = new XFont("Arial", 12, XFontStyle.Regular);
        gfx.DrawString(signerName, font, XBrushes.Black, new XPoint(x, y + height + 15));
    }






}

