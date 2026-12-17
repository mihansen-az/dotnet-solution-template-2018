namespace Strata.Utility.Template.Attribute
{
  using System;

  [AttributeUsage(AttributeTargets.Field)]
  public class StartupProjectNameAttribute : Attribute
  {
    public StartupProjectNameAttribute(string value) => Value = value;

    public string Value { get; }
  }
}
