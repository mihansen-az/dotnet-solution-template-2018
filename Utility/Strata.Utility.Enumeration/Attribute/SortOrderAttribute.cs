namespace Strata.Utility.Enumeration.Attribute
{
  using System;

  [AttributeUsage(AttributeTargets.Field)]
  public class SortOrderAttribute : Attribute
  {
    public SortOrderAttribute(int value) => Value = value;

    public int Value { get; }
  }
}
