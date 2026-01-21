using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Constans;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.Document;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using MigraDocCore.DocumentObjectModel;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using Xceed.Document.NET;

namespace IZI.DA.Presentation.WebApi.Controllers
{
    [Route("api/v1/documentsOutgoingText")]
    [ApiController]
    public class DocumentsOutgoingTextController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DocumentsOutgoingTextController> _logger;
        private readonly string TEMPLATE_PATH;
        private readonly IConfiguration _configuration;

        public DocumentsOutgoingTextController(IUnitOfWork unitOfWork, ILogger<DocumentsOutgoingTextController> logger, IWebHostEnvironment env, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            TEMPLATE_PATH = Path.Combine(env.ContentRootPath, "Templates", "word", "Outgoing.docx");
            _configuration = configuration;
        }
        [HttpGet("getAllListDocumentsOutgoingText")]
        public async Task<IActionResult> getAllListDocumentsOutgoingText(int pageNumber, int pageSize)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var datas = await _unitOfWork.DocumentsOutgoingText.GetAllAsync(pageNumber, pageSize);

            return Ok(datas);
        }

        [HttpGet("getAllListDocumentForwardingByDocumentId")]
        public async Task<IActionResult> GetAllListDocumentForwardingByDocumentId(int pageNumber, int pageSize, Guid documentId)
        {

            var datas = await _unitOfWork.DocumentForwarding.GetAllByDocumentIdAsync(pageNumber, pageSize, documentId);

            return Ok(datas);
        }
        [HttpGet("getListHistoryByDocumentId")]
        public async Task<IActionResult> GetListHistoryByDocumentId(int pageNumber, int pageSize, Guid documentId)
        {

            var datas = await _unitOfWork.DocumentsOutgoingText.GetListHistoryByDocumentId(pageNumber, pageSize, documentId);

            return Ok(datas);
        }
        [HttpGet("getAllPartnerByDocumentId")]
        public async Task<IActionResult> getAllPartnerByDocumentId(int pageNumber, int pageSize, Guid documentId)
        {

            var datas = await _unitOfWork.Partner.GetAllPartnerByDocumentIdAsync(pageNumber, pageSize, documentId);

            return Ok(datas);
        }
        [HttpGet("getListDocumentsOutgoingText")]
        public async Task<IActionResult> getListDocumentsOutgoingText(int pageNumber, int pageSize)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;

            var datas = await _unitOfWork.DocumentsOutgoingText.GetAllAsync(pageNumber, pageSize, idUserCurrent);

            var filteredData = await _unitOfWork.DocumentsOutgoingText.FilterAndSortDataAsync(datas.ListPayload!, idUserCurrent);

            return Ok(filteredData);
        }
        [HttpPost("insertDocumentsOutgoingText")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertDocumentsOutgoingText(DocumentsOutgoingTextModel documentsOutgoingTextModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var user = await _unitOfWork.User.GetByIdAsync(idUserCurrent);

            if (user == null || user.Payload == null)
            {
                return Ok(new TemplateApi<DocumentsOutgoingTextDTO>(null, null, "Người dùng không tồn tại!", false, 0, 0, 0, 0));
            }

            var unit = await _unitOfWork.Unit.GetByIdAsync(documentsOutgoingTextModel.SendingDepartmentId ?? Guid.Empty);

            var documentsOutgoingTextDTO = documentsOutgoingTextModel.Adapt<DocumentsOutgoingTextDTO>();

            documentsOutgoingTextDTO.Id = Guid.NewGuid();
            documentsOutgoingTextDTO.IsDeleted = false;
            documentsOutgoingTextDTO.Status = StatusConst.Document.NEW;
            documentsOutgoingTextDTO.SendingDepartmentCode = unit?.Payload?.UnitCode;
            documentsOutgoingTextDTO.SendingDepartmentName = unit?.Payload?.UnitName;
            documentsOutgoingTextDTO.Created = DateTime.Now;


            if (string.IsNullOrEmpty(documentsOutgoingTextDTO.Name))
            {
                return Ok(new TemplateApi<DocumentsOutgoingTextDTO>(null, null, "Vui lòng nhập tên văn bản!", false, 0, 0, 0, 0));
            }

            var result = await _unitOfWork.DocumentsOutgoingText.InsertAsync(documentsOutgoingTextDTO, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        [HttpPut("updateDocumentsOutgoingText")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateDocumentsOutgoingText(DocumentsOutgoingTextModel documentsOutgoingTextModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            var listDocumentForwarding = await _unitOfWork.DocumentForwarding.GetAllByDocumentIdAsync(0, 0, documentsOutgoingTextModel.Id);

            if (listDocumentForwarding?.ListPayload != null && listDocumentForwarding.ListPayload.Any(x => x.ToUserId == idUserCurrent))
            {
                return Ok(new TemplateApi<DocumentsIncomingTextDTO>(null, null, "Người dùng không có quyền chỉnh sửa!", false, 0, 0, 0, 0));
            }
            var user = await _unitOfWork.User.GetByIdAsync(idUserCurrent);

            if (user == null || user.Payload == null)
            {
                return Ok(new TemplateApi<DocumentsOutgoingTextDTO>(null, null, "Người dùng không tồn tại!", false, 0, 0, 0, 0));
            }

            var unit = await _unitOfWork.Unit.GetByIdAsync(documentsOutgoingTextModel.SendingDepartmentId ?? Guid.Empty);

            if (unit == null || unit.Payload == null)
            {
                return Ok(new TemplateApi<DocumentsOutgoingTextDTO>(null, null, "Đơn vị không tồn tại!", false, 0, 0, 0, 0));
            }



            var documentsOutgoingTextDto = documentsOutgoingTextModel.Adapt<DocumentsOutgoingTextDTO>();
            documentsOutgoingTextDto.SendingDepartmentCode = unit?.Payload?.UnitCode;
            documentsOutgoingTextDto.SendingDepartmentName = unit?.Payload?.UnitName;
            documentsOutgoingTextDto.Status = StatusConst.Document.EDIT;
            if (string.IsNullOrEmpty(documentsOutgoingTextDto.Name))
            {
                return Ok(new TemplateApi<DocumentsOutgoingTextDTO>(null, null, "Vui lòng nhập tên văn bản!", false, 0, 0, 0, 0));
            }

            var result = await _unitOfWork.DocumentsOutgoingText.UpdateAsync(documentsOutgoingTextDto, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);

            return Ok(result);
        }

        [HttpDelete("deleteDocumentsOutgoingText")]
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
                    return Ok(new TemplateApi<DocumentsOutgoingTextDTO>(null, null, "Văn bản đã được chuyển tiếp không thể xóa!", false, 0, 0, 0, 0));
                }
            }
            var result = await _unitOfWork.DocumentsOutgoingText.RemoveListAsync(idDocumentsInternalText, idUserCurrent, nameUserCurrent);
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
                var dict = await _unitOfWork.DocumentsOutgoingText.ExportPdfAsync(id);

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
                AddLine("Tên văn bản", dict["ten_van_ban"]);
                AddLine("Loại văn bản", dict["loai_van_ban"]);
                AddLine("Ngày phát hành", dict["ngay_phat_hanh"]);
                AddLine("Đơn vị soạn thảo", dict["don_vi_soan_thao"]);
                AddLine("Sổ đăng ký", dict["so_dang_ky"]);
                AddLine("Hình thức văn bản", dict["hinh_thuc_van_ban"]);
                AddLine("Mức độ bảo mật", dict["muc_do_bao_mat"]);
                AddLine("Ngày văn bản", dict["ngay_van_ban"]);
                AddLine("Mức độ quan trọng, khẩn cấp", dict["muc_do_khan_cap"]);
                AddLine("Người ký", dict["nguoi_ky"]);
                AddLine("Hồ sơ", dict["ho_so"]);
                AddLine("Bản bộ", dict["ban_bo"]);
                AddLine("Số trang", dict["so_trang"]);
                AddLine("Người liên quan", dict["nguoi_lien_quan"]);
                AddLine("Mô tả", dict["mo_ta"]);
                AddLine("Số tham chiếu", dict["so_tham_chieu"]);

                AddLine("Nơi nhận", null);

                var docxTable = dict["table_noi_nhan"] as Table;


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

                // ===== PDF RENDER =====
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

                return File(
                    bytes,
                    "application/pdf",
                    $"Van_Ban_Di_{id}.pdf"
                );
            }
            else
            {
                result = await _unitOfWork.DocumentsOutgoingText.ExportWordAsync(id, TEMPLATE_PATH);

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
                    $"Van_Ban_Di_{id}.docx"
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
}
