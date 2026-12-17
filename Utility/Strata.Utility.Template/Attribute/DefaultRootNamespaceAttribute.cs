namespace Strata.Utility.Template.Attribute
{
  using System;

  [AttributeUsage(AttributeTargets.Field)]
  public class DefaultRootNamespaceAttribute : Attribute
  {
    public DefaultRootNamespaceAttribute(string value) => Value = value;

    public string Value { get; }
  }
}
