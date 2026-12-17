namespace Strata.Utility.Template.Attribute
{
  using System;

  [AttributeUsage(AttributeTargets.Field)]
  public class ProjectTypeNameAttribute : Attribute
  {
    public ProjectTypeNameAttribute(string value) => Value = value;

    public string Value { get; }
  }
}
