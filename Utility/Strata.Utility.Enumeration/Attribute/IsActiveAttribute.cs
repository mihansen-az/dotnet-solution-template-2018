namespace Strata.Utility.Enumeration.Attribute
{
  using System;

  [AttributeUsage(AttributeTargets.Field)]
  public class IsActive : Attribute
  {
    public IsActive(bool value) => Value = value;

    public bool Value { get; }
  }
}
