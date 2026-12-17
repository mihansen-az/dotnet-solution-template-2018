namespace Strata.Utility.Template.Attribute
{
  using System;

  [AttributeUsage(AttributeTargets.Field)]
  public class IdAttribute : Attribute
  {
    public IdAttribute(string value) => Value = value;

    public string Value { get; }
  }
}
