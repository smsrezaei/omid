using FluentValidation;
using IdentityModel.OidcClient;
using Infrastructure.Common.Utility;
using Infrastructure.Contracts;
using Infrastructure.Contracts.Service;
using Infrastructure.Shared;
using Infrastructure.Shared.Dto;
using Infrastructure.Shared.Dto.ECommerce;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using NuGet.Protocol.Plugins;
using Presentation.Middleware.RateLimiting;
using Service.User;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using System.Net;
using System.Text;
using static Infrastructure.Common.Utility.Captcha;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[LimitRequests(MaxRequests = 2, TimeWindow = 5)]
    public class AccountController : BaseController
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;
        private readonly ILoggerManager _loggerManager;
        private readonly ILogger<AccountController> _logger;
        private readonly ISMSSender _smssender;
        private readonly ISmsVerificationCodeHistoryService _smsVerificationCodeHistoryService;
        private readonly IECommerceService _ECommerceService;
        private readonly IMemoryCache _cache;

        public AccountController(
            IUserService userService
            , ILoggerManager loggerManager
            , ILogger<AccountController> logger
            , ISMSSender smssender
            , ISmsVerificationCodeHistoryService smsVerificationCodeHistoryService
            , IECommerceService ECommerceService
            , IMemoryCache memoryCache
            , ITokenService tokenService
            ) 
        { 
            _userService = userService; 
            _loggerManager = loggerManager; 
            _logger = logger; 
            _smssender = smssender;
            _smsVerificationCodeHistoryService = smsVerificationCodeHistoryService;
            _ECommerceService = ECommerceService;
            _cache = memoryCache;
            _tokenService = tokenService;
        }

        [HttpGet]
        [Route(nameof(LoginRequest))]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CustomActionResult<CaptchaResult>), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginRequest(CancellationToken ct) {
            CustomActionResult<CaptchaResult> result = new CustomActionResult<CaptchaResult>();
            try
            {
                int width = 125;
                int height = 36;
                var captchaCode = Captcha.GenerateCaptchaCode();
                var captcha = new CaptchaResult();
                captcha.CaptchaByteData = this.createCaptcha(width, height, captchaCode);
                captcha.CaptchaCode= captchaCode;
                result.Data = captcha;
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
                result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
                result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
                if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
                result.IsSuccess = false;
                _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
            }
            return (Ok(result));
        }

        [HttpGet]
        [Route(nameof(LoginSendVerificationCode))]
        [AllowAnonymous]
        [LimitRequests(MaxRequests = 1, TimeWindow = 60)]
        [ProducesResponseType(typeof(CustomActionResult<string>), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginSendVerificationCode([FromQuery] string phoneNumber, CancellationToken ct)
        {
            CustomActionResult<string> result = new CustomActionResult<string>();
            try
            {
                Random generator = new Random();
                String randomNumber = generator.Next(10000, 99999).ToString("D5");
                await _smssender.SendSMS(phoneNumber, randomNumber);
                await _smsVerificationCodeHistoryService.Create(new Infrastructure.Shared.Dto.Observation.SmsVerificationCodeHistoryDto
                    { PhoneNumber = long.Parse(phoneNumber), VerificationCode = long.Parse(randomNumber) });

                result.Data = Infrastructure.Common.Utility.Rijndael.Encrypt(randomNumber);
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
                result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
                result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
                if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
                result.IsSuccess = false;
                _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
            }
            return (Ok(result));
        }
        [HttpGet]
        [Route(nameof(LoginCheckUserExistance))]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CustomActionResult<UserAuthenticationDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginCheckUserExistance([FromQuery] string phoneNumber, CancellationToken ct) {
            CustomActionResult<UserAuthenticationDto> result = new CustomActionResult<UserAuthenticationDto>();
            try
            {
                var query = await _userService.GetUserByUsername(phoneNumber);
                if (query == null) {
                    if (result.Data == null) result.ResponseType = (decimal)HttpStatusCode.NotFound;
                }
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
                result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
                result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
                if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
                result.IsSuccess = false;
                _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
            }
            return (Ok(result));
        }

        [HttpPost]
        [Route(nameof(LoginVerifySmsVerificationCode))]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CustomActionResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginVerifySmsVerificationCode([FromBody] Tuple<string, string> model) 
        {
            CustomActionResult result = new CustomActionResult();
            try
            {
                var data = await _smsVerificationCodeHistoryService.GetById(long.Parse(model.Item1));
                if (data == null || data.VerificationCode != long.Parse(model.Item2)) {
                    throw new Exception("Validation Failed : Verification Code Not Found Exception");
                }
                result.IsSuccess = true;
                result.ResponseDesc = Environment.NewLine + " data.CreatedDate " + data.CreatedDate
                    + Environment.NewLine + " DateTime.Now " + DateTime.Now;
            }
            catch (Exception ex)
            {
                result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
                result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
                result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
                if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
                result.IsSuccess = false;
                _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
            }
            return (Ok(result));
        }
        [HttpPost]
        [Route(nameof(LoginVerifyCaptchaCode))]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CustomActionResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginVerifyCaptchaCode([FromBody] Tuple<string, string> model) 
        {
            CustomActionResult result = new CustomActionResult();
            try
            {
                if (Infrastructure.Common.Utility.Rijndael.Decrypt(model.Item1) != model.Item2) {
                    throw new Exception("Validation Failed : Captcha Code Verification Failed Exception");
                }
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
                result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
                result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
                if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
                result.IsSuccess = false;
                _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
            }
            return (Ok(result));
        }
        [HttpPost]
        [Route(nameof(Login))]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CustomActionResult<TokenDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Login([FromBody] UserAuthenticationDto loginRequest, CancellationToken ct)
        {
            CustomActionResult<TokenDto> result = new CustomActionResult<TokenDto>();
            try
            {
                var query = await _userService.GetUser(loginRequest);
                if (query.IsSuccess)
                {
                    var ECommerce = (await _ECommerceService.GetByGuid(query.Data.Id));
                    if (!ECommerce.IsActive) { throw new Exception("Validation Error : User is disallowed to login ."); }
                    var ECommerceRoles = string.Join(",", (await _ECommerceService.GetUserRoles(
                        new Infrastructure.Shared.Dto.ECommerce.ECommerceUserDto { Id = ECommerce.Id })).ToList().Select(x => x.RoleName).ToList());
                    await _userService.SetLastLogin(ECommerce.Id);
                    result.Data = new TokenDto();
                    result.Data.AccessToken = await Infrastructure.Common.Utility.Token.GenerateToken( 
                        userName: query.Data.UserName
                        , userGuid: query.Data.Id
                        , userId: ECommerce.Id
                        , roles : ECommerceRoles);
                    result.Data.UserId = ECommerce.Id;
                    result.Data.Roles = ECommerceRoles;
                    result.Data.RefreshToken = query.Data.Id;
                    result.Data.Guid = query.Data.Id;
                    result.Data.UserName = query.Data.UserName;
                    result.IsSuccess = true;
                    try { await _tokenService.Set(result.Data); } catch (Exception ex) { }
                }
                else
                {
                    result.IsSuccess = false;
                }
            }
            catch (Exception ex)
            {
                result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
                result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
                result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
                if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
                result.IsSuccess = false;
                _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
            }
            return (Ok(result));
        }
        [HttpPost]
        [Route(nameof(LoginOTP))]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CustomActionResult<TokenDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginOTP([FromBody] UserAuthenticationOTPDto loginRequest, CancellationToken ct)
        {
            CustomActionResult<TokenDto> result = new CustomActionResult<TokenDto>();
            try
            {
                var query = await _userService.GetUserByUsername(loginRequest.UserName);
                if (query!= null)
                {
                    var data = await _smsVerificationCodeHistoryService.GetById(long.Parse(loginRequest.UserName));
                    if (data == null || data.VerificationCode != loginRequest.VerificationCode)
                    {
                        throw new Exception("Validation Failed : Verification Code Not Found Exception");
                    }
                    var ECommerce = (await _ECommerceService.GetByGuid(query.Id));
                    if (!ECommerce.IsActive) { throw new Exception("Validation Error : User is disallowed to login ."); }
                    var ECommerceRoles = string.Join(",", (await _ECommerceService.GetUserRoles(
                        new Infrastructure.Shared.Dto.ECommerce.ECommerceUserDto { Id = ECommerce.Id })).ToList().Select(x => x.RoleName).ToList());
                    await _userService.SetLastLogin(ECommerce.Id);
                    result.Data = new TokenDto();
                    result.Data.AccessToken = await Infrastructure.Common.Utility.Token.GenerateToken(
                        userName: query.UserName
                        , userGuid: query.Id
                        , userId: ECommerce.Id
                        , roles: ECommerceRoles);
                    result.Data.UserId = ECommerce.Id;
                    result.Data.Roles = ECommerceRoles;
                    result.Data.RefreshToken = query.Id;
                    result.Data.Guid = query.Id;
                    result.Data.UserName = query.UserName;
                    result.IsSuccess = true;
                    try { await _tokenService.Set(result.Data); } catch (Exception ex) { }
                }
                else
                {
                    result.IsSuccess = false;
                    result.ResponseType = (decimal)HttpStatusCode.NotFound;
                }
            }
            catch (Exception ex)
            {
                result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
                result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
                result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
                if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
                result.IsSuccess = false;
                _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
            }
            return (Ok(result));
        }
        [HttpPost]
        [Route(nameof(LoginWithRefreshToken))]
        [AllowAnonymous]
        [ProducesResponseType(typeof(CustomActionResult<TokenDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> LoginWithRefreshToken([FromBody] string refreshToken, CancellationToken ct) {
            CustomActionResult<TokenDto> result = new CustomActionResult<TokenDto>();
            try
            {
                var token = await _tokenService.Get(refreshToken);
                var accessToken = await Infrastructure.Common.Utility.Token.GenerateToken
                    (
                        userName: token.UserName,
                        userGuid: token.Guid,
                        userId: token.UserId,
                        roles: token.Roles
                    );
                token.AccessToken = accessToken;
                await _userService.SetLastLogin(token.UserId);
                //_cache.Set<TokenDto>(refreshToken, token, TimeSpan.FromDays(30));
                await _tokenService.Set(token);
                result.Data = token;
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
                if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
            }
            return (Ok(result));
        }
        [HttpPost]
        [Route(nameof(Register))]
        [ProducesResponseType(typeof(CustomActionResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> Register([FromBody] UserRegistrationDto model)
        {
            var result = new CustomActionResult();
            try
            {
                new UserRegistrationValidator().ValidateAndThrow(model);
                if (String.IsNullOrEmpty(model.Password)) model.Password = GenerateCaptchaCode(8);
                result = await _userService.RegisterUser(model);
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                result.ResponseDesc = Infrastructure.Common.Utility.RecursiveException.GetExceptionMessages(ex);
                result.StackTrace = Infrastructure.Common.Utility.RecursiveException.GetExceptionStackTrace(ex);
                result.ResponseType = (decimal)HttpStatusCode.InternalServerError;
                if (ex.Message.Contains("Validation")) result.ResponseType = (decimal)HttpStatusCode.BadRequest;
                result.IsSuccess = false;
                _logger.LogCritical(result.ResponseDesc); _loggerManager.LogError(result.ResponseDesc);
            }
            return Ok(result);
        }


        const string Letters = "12346789ABCDEFGHJKLMNPRTUVWXYZ";
        private string GenerateCaptchaCode(int length)
        {
            Random rand = new Random();
            int maxRand = Letters.Length - 1;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < length; i++){
                int index = rand.Next(maxRand);
                sb.Append(Letters[index]);
            }
            return sb.ToString();
        }
        private byte[] createCaptcha(int width , int height, string captchaCode) {
            using (var img = new Image<Rgba32>(width, height))
            {
                var fontFamilies = new string[] { "Arial" };
                Random random = new Random(); img.Mutate(ctx => ctx.BackgroundColor(Color.White));
                float x = 0, y = 0, position = 0;
                img.Mutate(ctx => ctx.DrawLine(Color.Gray, 10, new PointF[] { new PointF(0, 0), new PointF(width, height) }));
                img.Mutate(ctx => ctx.DrawLine(Color.Gray, 5, new PointF[] { new PointF(0, 0), new PointF(width, height) }));
                foreach (char c in captchaCode)
                {
                    var font = SystemFonts.CreateFont(fontFamilies[random.Next(0, fontFamilies.Length)], 20, FontStyle.Regular);
                    var location = new PointF(x + position, y);
                    img.Mutate(ctx => ctx.DrawText(c.ToString(), font, new Color(new Argb32(0.0f, 0.0f, 1.0f)), location));
                    position = position + 20;
                }
                var data = new MemoryStream();
                img.SaveAsPng(data);
                return data.ToArray();
            }
        }
    }
}
//https://github.com/VahidN/DNTCaptcha.Core/tree/master
// captcha.CaptchaByteData = new DNTCaptcha.Core.CaptchaImageProvider(new RandomNumberProvider(), _options).DrawCaptcha(captchaCode, SKColors.Black.ToString(), SKColors.White.ToString(), 16, "Tahoma");
// https://medium.com/agile-content-teamwork/captcha-generator-with-sixlabors-libs-on-net-core-3-c0d2600b01d5
// https://docs.sixlabors.com/
// https://docs.sixlabors.com/articles/fonts/index.html?tabs=tabid-1
// https://medium.com/source-words/how-to-manually-install-update-and-uninstall-fonts-on-linux-a8d09a3853b0
// SixLabors.ImageSharp.Drawing

//result.Data.EwanoToken = ewanoToken.result.data.token;
//result.Data.EwanoRefreshToken = ewanoToken.result.data.refreshToken;