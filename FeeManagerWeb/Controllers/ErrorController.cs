using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FeeManagerWeb.Controllers
{
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        [Route("Error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            switch (statusCode)
            {
                case 401:
                    ViewBag.ErrorMessage = "You are not authorized to access this resource.";
                    ViewBag.StatusCode = statusCode;
                    return View("Error401");
                
                case 403:
                    ViewBag.ErrorMessage = "Access to this resource is forbidden.";
                    ViewBag.StatusCode = statusCode;
                    return View("Error403");
                
                case 404:
                    ViewBag.ErrorMessage = "The resource you requested could not be found.";
                    ViewBag.StatusCode = statusCode;
                    return View("Error404");
                
                case 500:
                    ViewBag.ErrorMessage = "An internal server error occurred.";
                    ViewBag.StatusCode = statusCode;
                    return View("Error500");
                
                default:
                    ViewBag.ErrorMessage = "An error occurred while processing your request.";
                    ViewBag.StatusCode = statusCode;
                    return View("ErrorGeneric");
            }
        }

        [Route("Error")]
        public IActionResult Error()
        {
            return View();
        }
    }
}
