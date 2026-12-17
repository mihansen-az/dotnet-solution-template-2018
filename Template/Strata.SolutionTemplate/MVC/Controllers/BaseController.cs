namespace $basenamespace$.Web.Controllers
{
  using Microsoft.AspNetCore.Mvc;
  using Microsoft.Extensions.Configuration;

  public class BaseController : Controller
  {
    protected Options Options { get; }

    public BaseController(IConfiguration configuration)
    {
      Options = configuration.GetSection("Options").Get<Options>();
    }
  }
}
