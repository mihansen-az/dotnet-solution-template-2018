namespace $basenamespace$.Web.Controllers
{
  using Microsoft.AspNetCore.Mvc;
  using Microsoft.Extensions.Configuration;

  public class $defaultclassname$Controller : BaseController
  {
    public $defaultclassname$Controller(IConfiguration configuration) : base(configuration) { }

    [ResponseCache(Duration = 3600)]
    public IActionResult Index()
    {
      ViewBag.CompanyName = Options.CompanyName;

      return View();
    }

    public IActionResult $defaultclassname$()
    {
      return Json(Business.$defaultclassname$.GetId());
    }

    public IActionResult $defaultclassname$2()
    {
      return Json(Business.$defaultclassname$.GetObject());
    }
  }
}
