using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface;
using IZI.DA.Application.Utilities.Utils;
using IZI.DA.Domain.Kernel.Utils;
using IZI.DA.Presentation.Validation.Models.FinancialAccount;
using IZI.DA.Presentation.WebApi.Permission;
using Mapster;
using Microsoft.AspNetCore.Mvc;
namespace IZI.DA.Presentation.WebApi.Controllers
{
    [ApiController]
    [Route("api/v1/financialAccount")]
    public class FinancialAccountController : Controller
    {
        #region ===[ Private Members ]=============================================================

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<FinancialAccountController> _logger;

        #endregion

        #region ===[ Constructor ]=================================================================

        public FinancialAccountController(IUnitOfWork unitOfWork, ILogger<FinancialAccountController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        #endregion

        #region ===[ FinancialAccountController ]=================================================================

        // GET: api/FinancialAccount/getListFinancialAccount
        [HttpGet("getListFinancialAccount")]
        public async Task<IActionResult> GetListFinancialAccount(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.FinancialAccount.GetAllAsync(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // GET: api/FinancialAccount/getListFinancialAccountAvailable
        [HttpGet("getListFinancialAccountAvailable")]
        public async Task<IActionResult> GetListFinancialAccountAvailable(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.FinancialAccount.GetAllAvailable(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // GET: api/FinancialAccount/getListFinancialAccountByIdParent
        [HttpGet("getListFinancialAccountByIdParent")]
        public async Task<IActionResult> GetListFinancialAccountByIdParent(int pageNumber, int pageSize, Guid idParent)
        {
            var templateApi = await _unitOfWork.FinancialAccount.GetAllFinancialAccountByIdParent(idParent, pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // GET: api/FinancialAccount/getListFinancialAccountleaf
        [HttpGet("getListFinancialAccountLeaf")]
        public async Task<IActionResult> GetListFinancialAccountLeaf(int pageNumber, int pageSize)
        {
            var templateApi = await _unitOfWork.FinancialAccount.GetListFinancialAccountleaf(pageNumber, pageSize);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // GET: api/FinancialAccount/getFinancialAccountById
        [HttpGet("getFinancialAccountById")]
        public async Task<IActionResult> GetFinancialAccountById(Guid idFinancialAccount)
        {
            var templateApi = await _unitOfWork.FinancialAccount.GetByIdAsync(idFinancialAccount);
            _logger.LogInformation("Thành công : {message}", templateApi.Message);
            return Ok(templateApi);
        }

        // HttpPost: /api/FinancialAccount/insertFinancialAccount
        [HttpPost("insertFinancialAccount")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertFinancialAccount(FinancialAccountModel FinancialAccountModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var FinancialAccountDto = FinancialAccountModel.Adapt<FinancialAccountDTO>();

            FinancialAccountDto.Id = Guid.NewGuid();

            var result = await _unitOfWork.FinancialAccount.InsertAsync(FinancialAccountDto, idUserCurrent, nameUserCurrent);

            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        // HttpPost: /api/FinancialAccount/insertListFinancialAccount
        [HttpPost("insertListFinancialAccount")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> InsertListFinancialAccount(FinancialAccountModel financialAccountModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var financialAccountDto = financialAccountModel.Adapt<FinancialAccountDTO>();
            financialAccountDto.Created = DateTime.Now;
            financialAccountDto.CreatedByFullName = nameUserCurrent;

            // Insert cha
            financialAccountDto.Id = Guid.NewGuid();
            var result = await _unitOfWork.FinancialAccount.InsertAsync(financialAccountDto, idUserCurrent, nameUserCurrent);

            if (!result.Success)
            {
                return Ok(result);
            }

            // Insert children (nếu có)
            if (financialAccountDto.Children != null && financialAccountDto.Children.Any())
            {
                foreach (var child in financialAccountDto.Children)
                {
                    await InsertChildRecursive(child, financialAccountDto.Id, idUserCurrent, nameUserCurrent);
                }
            }

            return Ok(new TemplateApi<FinancialAccountDTO>(null, null, "Thêm mới đơn vị thành công!", true, 0, 0, 0, 0));
        }

        private async Task InsertChildRecursive(FinancialAccountDTO child, Guid parentId, Guid idUserCurrent, string nameUserCurrent)
        {
            child.Id = Guid.NewGuid();
            child.ParentFinanceAccountId = parentId;

            var result = await _unitOfWork.FinancialAccount.InsertAsync(child, idUserCurrent, nameUserCurrent);

            // Nếu có cháu (nhiều cấp) thì gọi lại đệ quy
            if (child.Children != null && child.Children.Any())
            {
                foreach (var sub in child.Children)
                {
                    await InsertChildRecursive(sub, child.Id, idUserCurrent, nameUserCurrent);
                }
            }
        }


        // HttpPut: api/FinancialAccount/UpdateFinancialAccount
        [HttpPut("updateFinancialAccount")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> UpdateFinancialAccount(FinancialAccountModel FinancialAccountModel)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;

            var FinancialAccountDto = FinancialAccountModel.Adapt<FinancialAccountDTO>();
            FinancialAccountDto.Modified = DateTime.Now;
            FinancialAccountDto.ModifiedByFullName = nameUserCurrent;

            var result = await _unitOfWork.FinancialAccount.UpdateAsync(FinancialAccountDto, idUserCurrent, nameUserCurrent);
            _logger.LogInformation("Thành công : {message}", result.Message);
            return Ok(result);
        }

        // HttpDelete: /api/FinancialAccount/DeleteFinancialAccount
        [HttpDelete("deleteFinancialAccount")]
        [Authorize(ListRole.User)]
        public async Task<IActionResult> DeleteFinancialAccount(List<Guid> idFinancialAccount)
        {
            var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
            var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
            //foreach (var item in idFinancialAccount)
            //{
            //    var getUserFinancialAccount = await _unitOfWork.FinancialAccount.GetByIdFinancialAccount(item);

            //    if (getUserFinancialAccount.Payload != null)
            //    {
            //        return Ok(new TemplateApi<RoleDTO>(null, null, "Đơn vị/phòng ban đã được sử dụng", false, 0, 0, 0, 0));
            //    }
            //}


            var result = await _unitOfWork.FinancialAccount.RemoveListAsync(idFinancialAccount, idUserCurrent, nameUserCurrent);
            return Ok(result);
        }

        // HttpPut: /api/FinancialAccount/HideFinancialAccount
        //[HttpPut("hideFinancialAccount")]
        //[Authorize(ListRole.User)]
        //public async Task<IActionResult> HideFinancialAccount(List<Guid> idFinancialAccount, bool isHide)
        //{
        //    var idUserCurrent = (Guid)Request.HttpContext.Items["UserId"]!;
        //    var nameUserCurrent = (string)Request.HttpContext.Items["UserName"]!;
        //    foreach (var item in idFinancialAccount)
        //    {
        //        var FinancialAccount = await _unitOfWork.FinancialAccount.GetByIdAsync(item);

        //        var getUserFinancialAccount = await _unitOfWork.FinancialAccount.GetByIdFinancialAccount(item);

        //        if (getUserFinancialAccount.Payload != null && isHide == true)
        //        {
        //            return Ok(new TemplateApi<RoleDTO>(null, null, "Đơn vị/phòng ban đang được sử dụng không thể khóa", false, 0, 0, 0, 0));
        //        }

        //        if (FinancialAccount.Payload == null || FinancialAccount.Payload == null)
        //        {
        //            return Ok(new TemplateApi<FinancialAccountDTO>(null, null, "Tài khoản có này không tồn tại !", false, 0, 0, 0, 0));
        //        }

        //        if (FinancialAccount.Payload.IsHide == true && isHide == true)
        //        {
        //            return Ok(new TemplateApi<FinancialAccountDTO>(null, null, "Phòng ban: " + FinancialAccount.Payload.FinancialAccountName + " đã được khóa !", false, 0, 0, 0, 0));
        //        }
        //        else if (FinancialAccount.Payload.IsHide == false && isHide == false)
        //        {
        //            return Ok(new TemplateApi<FinancialAccountDTO>(null, null, "Phòng ban: " + FinancialAccount.Payload.FinancialAccountName + " đã được kích hoạt !", true, 0, 0, 0, 0));
        //        }
        //        else if (idUserCurrent == item)
        //        {
        //            return Ok(new TemplateApi<UserDTO>(null, null, "Không thể thao tác trên tài khoản của bạn !", false, 0, 0, 0, 0));
        //        }
        //    }
        //    var result = await _unitOfWork.FinancialAccount.HideByList(idFinancialAccount, isHide, idUserCurrent, nameUserCurrent);
        //    return Ok(result);
        //}

        #endregion
    }
}
