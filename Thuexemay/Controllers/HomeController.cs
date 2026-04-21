using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Thuexemay.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace Thuexemay.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var exceptionHandlerPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        
        return View(new ErrorViewModel 
        { 
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            ExceptionMessage = exceptionHandlerPathFeature?.Error.Message,
            StackTrace = exceptionHandlerPathFeature?.Error.StackTrace,
            Path = exceptionHandlerPathFeature?.Path
        });
    }
}
