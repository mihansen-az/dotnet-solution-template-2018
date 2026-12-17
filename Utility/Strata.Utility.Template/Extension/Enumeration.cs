namespace Strata.Utility.Template.Extension
{
  using System;
  using System.Linq;
  using System.Reflection;

  using Attribute;

  public static class Enumeration
  {
    private const string NotFound = "Not found.";
    private const string Value = "Value";

    public static string GetId(this Enum value)
    {
      var customAttributes = GetAttributes(value).GetCustomAttributes<IdAttribute>().ToList();

      if (customAttributes.Count > 0) { return customAttributes[0].Value; }

      throw new ArgumentException(NotFound, Value);
    }

    public static string GetDefaultRootNamespace(this Enum value)
    {
      var customAttributes = GetAttributes(value).GetCustomAttributes<DefaultRootNamespaceAttribute>().ToList();

      if (customAttributes.Count > 0) { return customAttributes[0].Value; }

      throw new ArgumentException(NotFound, Value);
    }

    public static string GetProjectTypeName(this Enum value)
    {
      var customAttributes = GetAttributes(value).GetCustomAttributes<ProjectTypeNameAttribute>().ToList();

      if (customAttributes.Count > 0) { return customAttributes[0].Value; }

      throw new ArgumentException(NotFound, Value);
    }

    public static string GetStartupProjectName(this Enum value)
    {
      var customAttributes = GetAttributes(value).GetCustomAttributes<StartupProjectNameAttribute>().ToList();

      if (customAttributes.Count > 0) { return customAttributes[0].Value; }

      throw new ArgumentException(NotFound, Value);
    }

    private static MemberInfo GetAttributes(Enum value) => value.GetType().GetTypeInfo().GetMember(value.ToString())[0];
  }
}
