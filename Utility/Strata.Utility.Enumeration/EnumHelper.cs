namespace Strata.Utility.Enumeration
{
  using System;
  using System.Linq;

  public static class EnumHelper
  {
    private const string NoEnumWithGivenDescription = "An enumeration (of type '{0}') could not be found with the following description: '{1}'";
    private const string NoEnumWithGivenId = "An enumeration (of type '{0}') could not be found with the following id: '{1}'";

    public static T GetEnumFromDescription<T>(string value)
    {
      if (Enum.IsDefined(typeof(T), value))
      {
        return (T)Enum.Parse(typeof(T), value, true);
      }

      var enumNames = Enum.GetNames(typeof(T));

      foreach (var enumeration in enumNames.Select(enumName => Enum.Parse(typeof(T), enumName)).Where(enumeration => value == ((Enum)enumeration).GetDescription()))
      {
        return (T)enumeration;
      }

      throw new ArgumentException(string.Format(NoEnumWithGivenDescription, typeof(T).Name, value));
    }

    public static T GetEnumFromId<T>(int value)
    {
      var enumNames = Enum.GetNames(typeof(T));

      foreach (var enumeration in enumNames.Select(enumName => Enum.Parse(typeof(T), enumName)).Where(enumeration => value == ((Enum)enumeration).GetId()))
      {
        return (T)enumeration;
      }

      throw new ArgumentException(string.Format(NoEnumWithGivenId, typeof(T).Name, value.ToString()));
    }

    public static T StringToEnum<T>(string name) => (T)Enum.Parse(typeof(T), name);
  }
}
