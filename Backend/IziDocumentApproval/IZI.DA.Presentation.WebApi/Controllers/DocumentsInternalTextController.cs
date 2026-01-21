using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Document;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using MigraDocCore.DocumentObjectModel;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;



namespace IZI.DA.Presentation.WebApi.Controllers;

[Route("api/v1/documentsInternalText")]
[ApiController]
public class DocumentsInternalTextController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<DocumentsInternalTextController> _logger;
    private readonly string TEMPLATE_PATH_WORD;

    private readonly IConfiguration _configuration;

    public DocumentsInternalTextController(IUnitOfWork unitOfWork, ILogger<DocumentsInternalTextController> logger, IWebHostEnvironment env, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
        TEMPLATE_PATH_WORD = Path.Combine(env.ContentRootPath, "Templates", "word", "Internal.docx");
        _configuration = configuration;

    }

    [HttpGet("getAllListDocumentInternalText")]
    public async Task<IActionResult> GetAllListDocumentInternalText(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var datas = await _unitOfWork.DocumentsInternalText.GetAllAsync(pageNumber, pageSize);

        return Ok(datas);
    }


    [HttpGet("getListDocumentInternalText")]
    public async Task<IActionResult> GetListDocumentInternalText(int pageNumber, int pageSize)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

        var datas = await _unitOfWork.DocumentsInternalText.GetAllAsync(pageNumber, pageSize, idUserCurrent);

        var filteredData = await _unitOfWork.DocumentsOutgoingText.FilterAndSortDataAsync(datas.ListPayload!, idUserCurrent);

        return Ok(filteredData);
    }


    [HttpGet("getListReceivingDepartmentDocumentsInternalText")]
    public async Task<IActionResult> GetListReceivingDepartmentDocument(Guid idDocument, int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.ReceivingDepartmentDocument.GetByIdDocumentAsync(idDocument, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getAttachmentFileByIdDocumentsInternalText")]
    public async Task<IActionResult> GetAttachmentFileByIdDocument(Guid idDocument, int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.ReceivingDepartmentDocument.GetAttachmentFileByIdDocumentAsync(idDocument, pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    [HttpGet("getListDocumentsInternalTextAvailable")]
    public async Task<IActionResult> GetListDocumentsInternalTextAvailable(int pageNumber, int pageSize)
    {
        var templateApi = await _unitOfWork.DocumentsInternalText.GetAllAvailable(pageNumber, pageSize);
        _logger.LogInformation("Thành công : {message}", templateApi.Message);
        return Ok(templateApi);
    }

    //[HttpGet("getListWorkflowDocument")]
    //public async Task<IActionResult> GetListWorkflowDocument(int pageNumber, int pageSize)
    //{
    //    var templateApi = await _unitOfWork.WorkflowDocument.GetAllAsync(pageNumber, pageSize);
    //    _logger.LogInformation("Thành công : {message}", templateApi.Message);
    //    return Ok(templateApi);
    //}

    [HttpPost("insertDocumentInternalText")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> InsertDocumentInternalText(DocumentsInternalTextModel documentsInternalTextModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var user = await _unitOfWork.User.GetByIdAsync(idUserCurrent);

        if (user == null || user.Payload == null)
        {
            return Ok(new TemplateApi<DocumentsInternalTextDTO>(null, null, "Người dùng không tồn tại!", false, 0, 0, 0, 0));
        }

        var unit = await _unitOfWork.Unit.GetByIdAsync(documentsInternalTextModel.SendingDepartmentId ?? Guid.Empty);

        var documentsInternalTextDto = documentsInternalTextModel.Adapt<DocumentsInternalTextDTO>();

        documentsInternalTextDto.Id = Guid.NewGuid();
        documentsInternalTextDto.IsDeleted = false;

        documentsInternalTextDto.SendingDepartmentCode = unit?.Payload?.UnitCode;
        documentsInternalTextDto.SendingDepartmentName = unit?.Payload?.UnitName;
        documentsInternalTextDto.Created = DateTime.Now;


        if (string.IsNullOrEmpty(documentsInternalTextDto.Name))
        {
            return Ok(new TemplateApi<DocumentsOutgoingTextDTO>(null, null, "Vui lòng nhập tên văn bản!", false, 0, 0, 0, 0));
        }

        var result = await _unitOfWork.DocumentsInternalText.InsertAsync(documentsInternalTextDto, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);
        return Ok(result);
    }

    [HttpPut("updateDocumentsInternalText")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> UpdateDocumentsInternalText(DocumentsInternalTextModel documentsInternalTextModel)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

        var user = await _unitOfWork.User.GetByIdAsync(idUserCurrent);

        if (user == null || user.Payload == null)
        {
            return Ok(new TemplateApi<DocumentsOutgoingTextDTO>(null, null, "Người dùng không tồn tại!", false, 0, 0, 0, 0));
        }

        var unit = await _unitOfWork.Unit.GetByIdAsync(documentsInternalTextModel.SendingDepartmentId ?? Guid.Empty);

        if (unit == null || unit.Payload == null)
        {
            return Ok(new TemplateApi<DocumentsInternalTextDTO>(null, null, "Đơn vị không tồn tại!", false, 0, 0, 0, 0));
        }
        var listDocumentForwarding = await _unitOfWork.DocumentForwarding.GetAllByDocumentIdAsync(0, 0, documentsInternalTextModel.Id);
        var listHandle = await _unitOfWork.Handler.GetAllByDocumentIdAsync(0, 0, documentsInternalTextModel.Id);
        if (listHandle?.ListPayload != null && !listHandle.ListPayload.Any(x => x.ToUserId == idUserCurrent))
        {
            if (listDocumentForwarding?.ListPayload != null && listDocumentForwarding.ListPayload.Any(x => x.ToUserId == idUserCurrent))
            {
                return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Người dùng không có quyền chỉnh sửa!", false, 0, 0, 0, 0));
            }
        }

        var documentsInternalTextDto = documentsInternalTextModel.Adapt<DocumentsInternalTextDTO>();
        documentsInternalTextDto.SendingDepartmentCode = unit?.Payload?.UnitCode;
        documentsInternalTextDto.SendingDepartmentName = unit?.Payload?.UnitName;

        if (string.IsNullOrEmpty(documentsInternalTextDto.Name))
        {
            return Ok(new TemplateApi<DocumentsOutgoingTextDTO>(null, null, "Vui lòng nhập tên văn bản!", false, 0, 0, 0, 0));
        }

        var result = await _unitOfWork.DocumentsInternalText.UpdateAsync(documentsInternalTextDto, idUserCurrent, nameUserCurrent);

        _logger.LogInformation("Thành công : {message}", result.Message);

        return Ok(result);
    }

    [HttpDelete("deleteDocumentsInternalText")]
    [Authorize(ListRole.User)]
    public async Task<IActionResult> DeleteDocumentsInternalText(List<Guid> idDocumentsInternalText)
    {
        var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        foreach (var item in idDocumentsInternalText)
        {
            var listDocumentForwarding = await _unitOfWork.DocumentForwarding.GetAllByDocumentIdAsync(0, 0, item);
            var check = listDocumentForwarding?.ListPayload?.Where(x => x.Type == 1);
            if (check.Count() > 0)
            {
                return Ok(new TemplateApi<DocumentsInternalTextDTO>(null, null, "Văn bản đã được chuyển tiếp không thể xóa!", false, 0, 0, 0, 0));
            }
        }

        var result = await _unitOfWork.DocumentsInternalText.RemoveListAsync(idDocumentsInternalText, idUserCurrent, nameUserCurrent);
        return Ok(result);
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

            var dict = await _unitOfWork.DocumentsInternalText.ExportPdfAsync(id);

            if (dict == null || dict.Count == 0)
                return BadRequest("Không lấy được dữ liệu xuất PDF!");

            // ============================
            // Tạo PDF bằng MigraDoc
            // ============================

            var company = await _unitOfWork.GeneralInformation.GetByIdAsync();

            var doc = new MigraDocCore.DocumentObjectModel.Document();

            doc.DefaultPageSetup.LeftMargin = "2cm";
            doc.DefaultPageSetup.RightMargin = "2cm";
            doc.DefaultPageSetup.TopMargin = "2cm";

            var section = doc.AddSection();

            var tableHeader = section.AddTable();
            tableHeader.Borders.Width = 0;

            tableHeader.AddColumn("7cm");
            tableHeader.AddColumn("9cm");

            var roww = tableHeader.AddRow();
            roww.Cells[0].VerticalAlignment = MigraDocCore.DocumentObjectModel.Tables.VerticalAlignment.Top;
            roww.Cells[1].VerticalAlignment = MigraDocCore.DocumentObjectModel.Tables.VerticalAlignment.Top;

            // ===== LEFT SIDE =====
            var left = roww.Cells[0].AddParagraph();
            left.AddFormattedText(company.Payload.OrganizationName.ToString(), TextFormat.Bold);
            left.AddLineBreak();
            left.Format.Font.Size = 12;
            left.Format.Alignment = ParagraphAlignment.Center;

            // ===== RIGHT SIDE =====
            var right = roww.Cells[1].AddParagraph();
            right.AddFormattedText("CỘNG HOÀ XÃ HỘI CHỦ NGHĨA VIỆT NAM", TextFormat.Bold);
            right.AddLineBreak();
            right.AddText("Độc lập - Tự do - Hạnh phúc");
            right.Format.Alignment = ParagraphAlignment.Center;
            right.Format.Font.Size = 12;
            right.AddLineBreak();
            section.AddParagraph().Format.SpaceAfter = "0.3cm";
            right.AddLineBreak();


            // ===== Title =====
            //var title = section.AddParagraph(dict["ten_van_ban"].ToUpper());
            //title.Format.Alignment = ParagraphAlignment.Center;
            //title.Format.Font.Size = 14;
            //title.Format.Font.Bold = true;
            //title.Format.SpaceAfter = "0.3cm";
            //title.Format.Font.Name = "Times New Roman";

            // =======================
            //     TÊN VĂN BẢN
            // =======================
            var title = section.AddParagraph();
            title.AddFormattedText(dict["ten_van_ban"], TextFormat.Bold);
            title.Format.Font.Size = 10;
            title.Format.Alignment = ParagraphAlignment.Center;
            title.Format.SpaceAfter = Unit.FromCentimeter(0.5);


            // Helper thêm 1 dòng label + value
            void AddLine(string label, string value)
            {
                var p = section.AddParagraph();
                p.AddFormattedText(label + ": ", TextFormat.Bold);
                p.AddText(value);
                p.Format.SpaceAfter = Unit.FromPoint(4);
            }

            // =======================
            //      CÁC DÒNG THÔNG TIN
            // =======================

            AddLine("Loại văn bản", dict["loai_van_ban"]);
            AddLine("Đơn vị soạn thảo", dict["don_vi_xoan_thao"]);
            AddLine("Tình trạng", dict["tinh_trang"]);
            AddLine("Hình thức văn bản", dict["hinh_thuc_van_ban"]);
            AddLine("Mức độ khẩn cấp", dict["muc_do_khan_cap"]);
            AddLine("Ngày phát hành", dict["ngay_phat_hanh"]);
            AddLine("Sổ đăng ký", dict["so_dang_ky"]);
            AddLine("Hạn xử lý", dict["han_xu_ly"]);
            AddLine("Mức độ bảo mật", dict["muc_do_bao_mat"]);
            AddLine("Bản bộ", dict["ban_bo"]);
            AddLine("Hồ sơ", dict["ho_so"]);
            AddLine("Số trang", dict["so_trang"]);
            AddLine("Người liên quan", dict["nguoi_lien_quan"]);
            AddLine("Mô tả", dict["mo_ta"]);
            AddLine("Kết quả xử lý", dict["ket_qua_xu_ly"]);
            AddLine("Số tham chiếu", dict["so_tham_chieu"]);







            // ============================
            // Render PDF ra file tạm
            // ============================
            string outputPath = Path.Combine(
                Path.GetTempPath(),
                $"vb_{id}_{DateTime.Now.Ticks}.pdf"
            );

            var pdfRenderer = new MigraDocCore.Rendering.PdfDocumentRenderer(true)
            {
                Document = doc
            };
            pdfRenderer.RenderDocument();

            var listSignatures = await _unitOfWork.DocumentsIncomingText.GetSignaturesAsync(id);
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

            // Trả về file PDF
            return File(
                bytes,
                "application/pdf",
                $"Van_Ban_Noi_Bo_{id}.pdf"
            );
        }
        else
        {
            result = await _unitOfWork.DocumentsInternalText.ExportWordAsync(id, TEMPLATE_PATH_WORD);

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
                $"Van_Ban_Noi_Bo_{id}.docx"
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

