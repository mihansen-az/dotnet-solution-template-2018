namespace $basenamespace$.WebApi.Controllers
{
  using Microsoft.AspNetCore.Mvc;

  [Route("api")]
  public class PublicController : Controller
  {
    [HttpGet]
    [Route("is-alive")]
    public bool IsAlive()
    {
      return true;
    }
  }
}
