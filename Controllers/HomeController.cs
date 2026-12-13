using FirstMLMMVC.Interfaces;
using FirstMLMMVC.Models;
using FirstMLMMVC.Services;
using FirstMLMMVC.ViewModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace FirstMLMMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAccount _accountServices;

        public HomeController(IAccount accountServices)
        {
            _accountServices = accountServices;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Registration(string? @ref)
        {
            var model = new RegisterVM();

            if (!string.IsNullOrEmpty(@ref))
            {
                model.SponsorId = @ref;
                var sponsorDetails = await _accountServices.getsponsorDetailsAsync(@ref);
                if (sponsorDetails != null)
                {
                    model.IntroRegNo = sponsorDetails.regno;
                    model.SponsorName = sponsorDetails.name;
                }
                else
                {
                    return NotFound();
                }
            }
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Registration(RegisterVM rvm)
        {
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key} : {error.ErrorMessage}");
                    }
                }

                return View(rvm);
            }
            var res = await _accountServices.RegisterAsync(rvm);
            if (res > 0)
            {
                TempData["RegNo"] = res.ToString();
                TempData["success"] = "success";
                ModelState.Clear();
            }
            return RedirectToAction("ConfirmationPage");
        }
        [HttpGet]
        public async Task<IActionResult> GetSponsorRegNo(string loginId)
        {
            if (string.IsNullOrWhiteSpace(loginId))
                return Json(new { success = false });

            var regNo = await _accountServices.GetinroRegnoasync(loginId);

            if (regNo == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Sponsor not found."
                });
            }

            return Json(new
            {
                success = true,
                regNo = regNo,
            });
        }
        [HttpGet]
        public async Task<IActionResult> GetSponsorDetails(string loginId)
        {
            if (string.IsNullOrWhiteSpace(loginId))
                return Json(new { success = false });

            var res = await _accountServices.getsponsorDetailsAsync(loginId);

            if (res == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Sponsor not found."
                });
            }

            return Json(new
            {
                success = true,
                regNo = res.regno,
                name=res.name
            });
        }
        [HttpGet]
        public async Task<IActionResult> ConfirmationPage(ConfirmationVM cvm)
        {
            var regNo = TempData["RegNo"]?.ToString();
            if (string.IsNullOrWhiteSpace(regNo))
                return NotFound();

            var res = await _accountServices.getloginDetailsasync(regNo);
            if (res == null)
            {
                TempData["error"] = "something went wrong";
                return View();
            }

            return View(res);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM lvm)
        {
            if (!ModelState.IsValid)
            {
                return View(lvm);
            }
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                            ?? "App";

            var user = await _accountServices.LoginAsync(
                lvm.LoginId,lvm.Password,ipAddress);

            if (user == null)
            {
                ModelState.AddModelError("","Invalid Login ID or Password");
                return View(lvm);
            }

            if (user.Active != 1)
            {
                ModelState.AddModelError( "","Your account is inactive");
                return View(lvm);
            }
            var claims = new List<Claim>
            {
               new Claim( ClaimTypes.NameIdentifier, user.RegNo.ToString()),
               new Claim( ClaimTypes.Name,user.Name ?? ""),
               new Claim("RegNo",user.RegNo.ToString()),
               new Claim("LoginId",user.LoginId ?? ""),
               new Claim("isActive",user.Active.ToString())
            };
            var identity = new ClaimsIdentity(claims,"MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync("MyCookieAuth",principal);
            return RedirectToAction("Dashboard","user");
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
