namespace Strata.Utility.Enumeration.Attribute
{
  using System;

  [AttributeUsage(AttributeTargets.Field)]
  public class IdAttribute : Attribute
  {
    public IdAttribute(int value) => Value = value;

    public int Value { get; }
  }
}
