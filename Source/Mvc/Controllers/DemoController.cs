namespace Mvc.Controllers
{
  using Microsoft.AspNetCore.Mvc;
  using Microsoft.Extensions.Configuration;

  public class DemoController : BaseController
  {
    public DemoController(IConfiguration configuration) : base(configuration) { }

    [ResponseCache(Duration = 3600)]
    public IActionResult Index()
    {
      ViewBag.CompanyName = Options.CompanyName;

      return View();
    }

    public IActionResult Demo()
    {
      return Json(Business.Demo.GetId());
    }

    public IActionResult Demo2()
    {
      return Json(Business.Demo.GetObject());
    }
  }
}
