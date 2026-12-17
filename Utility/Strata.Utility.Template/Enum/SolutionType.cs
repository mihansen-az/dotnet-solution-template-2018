namespace Strata.Utility.Template.Enum
{
  using Attribute;

  public enum SolutionType
  {
    [DefaultRootNamespace("Company")]
    [ProjectTypeName("Web")]
    [StartupProjectName("MVC")]
    MvcWebsite,

    [DefaultRootNamespace("Company.Utility")]
    UtilityLibrary,

    [DefaultRootNamespace("Company")]
    [ProjectTypeName("WebApi")]
    [StartupProjectName("WebApi")]
    WebApi
  }
}
