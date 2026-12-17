namespace $basenamespace$.Web.Controllers
{
  using System;

  using Microsoft.Extensions.Configuration;

  public class ApiController : BaseController
  {
    public ApiController(IConfiguration configuration) : base(configuration) { }

    public string CompanyName()
    {
      return Options.CompanyName;
    }

    public string Copyright()
    {
      return $"© {DateTime.Now.Year} {Options.CompanyName}";
    }

    public string LastUpdatedDate()
    {
      return $"Last Updated: {DateTime.Now:MM/dd/yyyy HH:mm}";
    }

    public string Title()
    {
      return "$projectname$";
    }
  }
}
