using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using EFlow.Core;
using EFlow.Core.Credential;
using EFlow.Core.Extension;
using EFlow.Domain.Definations.Credential;
using EFlow.Domain.Definations.ExternalAuthModels.LinkedIn;
using EFlow.Domain.Definations.ExternalAuthModels.LinkedIn.MailAddress;
using EFlow.Domain.Entity;
using EFlow.Domain.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EFlow.UI.Controllers
{
    public class AuthController : Controller
    {
        private readonly ICredentialService credentialService;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IEncrypt encrypt;
        public AuthController(ICredentialService credentialService, IHttpContextAccessor httpContextAccessor, IEncrypt _encrypt)
        {
            this.credentialService = credentialService;
            this.httpContextAccessor = httpContextAccessor;
            this.encrypt = _encrypt;
        }

        public IActionResult Index()
        {
            //var isLogin = credentialService.Login(CredentialType.User, "alpercicek", "123123");
            //HttpContext.Session.SetAuth(isLogin as AuthMember);
            //var ccc = JsonConvert.DeserializeObject<CredentialMember>(HttpContext.Session.GetString("eaAuth"));
            return View();
        }
        public IActionResult Login()
        {
            //var isLogin = credentialService.Login(CredentialType.User, "alpercicek", "123123");
            //HttpContext.Session.SetAuth(isLogin as AuthMember);
            //var ccc = JsonConvert.DeserializeObject<CredentialMember>(HttpContext.Session.GetString("eaAuth"));
            return Redirect("~/Dashboard/Index");
        }

        //[HttpPost]
        //public IActionResult CreateUser(AuthMember authMember,string password)
        //{
        //    var isCreate = credentialService.CreateLogin(authMember, password);
        //    if (isCreate)
        //    {
        //        var isLogin = credentialService.Login(CredentialType.User, authMember.UserCode, password);
        //        if (isLogin != null)
        //        {
        //            HttpContext.Session.SetAuth(isLogin as AuthMember);
        //            TempData["ErrorMessage"] = null;
        //            return Redirect("~/Dashboard/Index");
        //        }
        //    }
        //    TempData["ErrorMessage"] = "Kullanıcı oluşturulamadı. Lütfen tekrar deneyiniz..";
        //    return Redirect("~/Home/Index");
        //}

        [HttpPost]
        public IActionResult Login(string userName, string password)
        {
            var isLogin = credentialService.Login(CredentialType.User, userName, password);
            if (isLogin != null)
            {
                HttpContext.Session.SetAuth(isLogin as AuthMember);
                TempData["ErrorMessage"] = null;
                return Redirect("~/Dashboard/Index");
            }
            TempData["ErrorMessage"] = "Kullanıcı adı veya sifresi bulunamadı. Lütfen tekrar deneyiniz..";
            return Redirect("~/Home/Index");
        }

        public JsonResult LoginResult(string userName, string password)
        {
            var isLogin = credentialService.Login(CredentialType.User, userName, password);
            if (isLogin != null)
            {
                HttpContext.Session.SetAuth(isLogin as AuthMember);
                TempData["ErrorMessage"] = "Kullanıcı adı veya sifresi bulunamadı. Lütfen tekrar deneyiniz..";
                return Json("");
            }

            return Json("");
        }


        [HttpPost]
        public IActionResult CreateCredantial(Users users)
        {
            var authUser= credentialService.CreateCredential(users);
            if (authUser != null)
            {
                HttpContext.Session.SetAuth(authUser as AuthMember);
                return Redirect("~/Dashboard/Index");
            }
            return Redirect("~/Home/Index");
        }

        #region ExternalAuthProvider
        public async Task<IActionResult> LinkedIn(string code)
        {
            var accessTokenClient = new HttpClient() { BaseAddress = new Uri("https://www.linkedin.com/oauth/v2/accessToken") };
            var accessTokenUrl = $"?grant_type=authorization_code&code={code}&redirect_uri=http://{Request.Host.Value}/Auth/LinkedIn" + "&client_id=7704xt6s9rdtbh&client_secret=UVf5bblnR6aPwQMj";
            var accesTokenResponse = await accessTokenClient.GetAsync(accessTokenUrl);
            var accessTokenJsonResponse = await accesTokenResponse.Content.ReadAsStringAsync();

            var jsonModel = JsonConvert.DeserializeObject<LinkedInAccessToken>(accessTokenJsonResponse);


            var apiClient = new HttpClient
            {
                BaseAddress = new Uri("https://api.linkedin.com")

            };
            apiClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", jsonModel.access_token);
            var url = "https://api.linkedin.com/v2/me?projection=(id,firstName,lastName,maidenName,profilePicture(displayImage~:playableStreams))";

            var response = await apiClient.GetAsync(url);
            var jsonResponse = await response.Content.ReadAsStringAsync();
            jsonResponse = jsonResponse.Replace("~", "2");
            LinkedInProfile linkedInProfile = JsonConvert.DeserializeObject<LinkedInProfile>(jsonResponse);

            url = "https://api.linkedin.com/v2/emailAddress?q=members&projection=(elements*(handle~))";
            response = await apiClient.GetAsync(url);
            jsonResponse = await response.Content.ReadAsStringAsync();
            jsonResponse = jsonResponse.Replace("~", "Mail");
            LinkedInMailAddress linkedInMail = JsonConvert.DeserializeObject<LinkedInMailAddress>(jsonResponse);

            if (string.IsNullOrEmpty(linkedInProfile?.id))
            {
                return Redirect("~/Home/Index");
            }

            var currentUser = credentialService.ExternalProviderLogin(linkedInProfile.id);
            if (currentUser == null)
            {
                Users newUser = new Users()
                {
                    ExternalAuthId = linkedInProfile.id,
                    IsVerified = false,
                    Name = linkedInProfile.firstName.localized.tr_TR ?? linkedInProfile.firstName.localized.en_US,
                    Surname = linkedInProfile.lastName.localized.tr_TR ?? linkedInProfile.lastName.localized.en_US,
                    Password = encrypt.EncryptData(linkedInProfile.id),
                    UserCode = linkedInMail.elements.FirstOrDefault().handleMail.emailAddress,
                    UserType = (short)CredentialType.User,
                    VerifiedCode = encrypt.EncryptData(linkedInProfile.id).Substring(0, 5)
                };
                currentUser = credentialService.CreateExternalCredential(newUser);
            }

            HttpContext.Session.SetAuth(currentUser as AuthMember);

            return Redirect("~/Dashboard/Index");
        }


        [HttpPost("~/signin")]
        public async Task<IActionResult> SignIn([FromForm] string provider)
        {
            if (string.IsNullOrWhiteSpace(provider))
            {
                return BadRequest();
            }

            if (!await HttpContext.IsProviderSupportedAsync(provider))
            {
                return BadRequest();
            }

            // Instruct the middleware corresponding to the requested external identity
            // provider to redirect the user agent to its own authorization endpoint.
            // Note: the authenticationScheme parameter must match the value configured in Startup.cs
            return Challenge(new AuthenticationProperties { RedirectUri = "/" }, provider);
        } 
        #endregion

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Redirect("~/Home/Index");
        }
    }
}