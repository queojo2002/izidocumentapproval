using IZI.DA.Application.Dto.DTOs;
using IZI.DA.Application.Interface.Interface.IRepositories;
using IZI.DA.Application.Interface.Interface.IServices;
using IZI.DA.Application.Utilities.Utils;
using System.Net;
using System.Text.Json;

namespace IZI.DA.Presentation.WebApi.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<AuthenticationMiddleware> _logger;
        private readonly IUserRepository _userRepository;
        private readonly IJwtProviderService _jwtProviderService;

        public AuthenticationMiddleware(RequestDelegate next, ILogger<AuthenticationMiddleware> logger, IUserRepository userRepository, IJwtProviderService jwtProviderService)
        {
            _next = next;
            _logger = logger;
            _userRepository = userRepository;
            _jwtProviderService = jwtProviderService;
        }

        /// <summary>
        /// this function to handle request and respond in backend system
        /// </summary>
        /// <param name="httpContext"></param>
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                //getting jwt from request
                var jwt = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                //extracting email value from token
                var userEmail = _jwtProviderService.ValidateToken(jwt ?? "");

                //getting user by email from database
                var user = await _userRepository.UserByEmail(userEmail ?? "");
                // if it's match by condition and then add value id user and name user to request
                if (user?.Payload?.Id is not null && user?.Payload?.Id != Guid.Empty)
                {
                    httpContext.Items["UserId"] = user?.Payload.Id;
                    httpContext.Items["UserTypeId"] = user?.Payload.UserTypeId;
                    httpContext.Items["UnitId"] = user?.Payload.UnitId;
                    httpContext.Items["UserName"] = user?.Payload.FullName;
                }

                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        /// <summary>
        /// handling request or respond if it's may occur the error and logging to the file
        /// </summary>
        /// <param name="context"></param>
        /// <param name="exception"></param>
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            var response = context.Response;
            response.StatusCode = (int)HttpStatusCode.BadRequest;

            var errorResponse = new TemplateApi<UserDTO>(null, null, "Đã xảy ra lỗi !", false, 0, 0, 0, 0);

            _logger.LogError("Đã xảy ra lỗi - {exception}", exception.Message);
            var result = JsonSerializer.Serialize(errorResponse);
            await context.Response.WriteAsync(result);
        }
    }
}