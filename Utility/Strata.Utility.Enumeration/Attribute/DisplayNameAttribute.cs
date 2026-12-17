namespace Strata.Utility.Enumeration.Attribute
{
  using System;

  [AttributeUsage(AttributeTargets.Field)]
  public class DisplayNameAttribute : Attribute
  {
    public DisplayNameAttribute(string value) => Value = value;

    public string Value { get; }
  }
}
