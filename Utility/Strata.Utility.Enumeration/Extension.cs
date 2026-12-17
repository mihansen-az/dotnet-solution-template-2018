namespace Strata.Utility.Enumeration
{
  using System;
  using System.Collections.Generic;
  using System.ComponentModel;
  using System.Linq;
  using System.Reflection;

  using Attribute;

  using DisplayNameAttribute = Attribute.DisplayNameAttribute;

  public static class Extension
  {
    private const string NotFound = "Not found.";
    private const string Value = "Value";

    public static string GetDescription(this Enum value)
    {
      var customAttributes = GetAttributes(value).GetCustomAttributes<DescriptionAttribute>().ToList();

      if (customAttributes.Count > 0) { return customAttributes[0].Description; }

      throw new ArgumentException(NotFound, Value);
    }

    public static string GetDisplayName(this Enum value)
    {
      var customAttributes = GetAttributes(value).GetCustomAttributes<DisplayNameAttribute>().ToList();

      if (customAttributes.Count > 0) { return customAttributes[0].Value; }

      throw new ArgumentException(NotFound, Value);
    }

    public static string GetName(this Enum value) => value.ToString();

    public static int GetId(this Enum value)
    {
      var customAttributes = GetAttributes(value).GetCustomAttributes<IdAttribute>().ToList();

      if (customAttributes.Any()) { return customAttributes.First().Value; }

      throw new ArgumentException(NotFound, Value);
    }

    public static int GetSortOrder(this Enum value)
    {
      var customAttributes = GetAttributes(value).GetCustomAttributes<SortOrderAttribute>().ToList();

      if (customAttributes.Any()) { return customAttributes.First().Value; }

      throw new ArgumentException(NotFound, Value);
    }

    public static int GetValue(this Enum value) => Convert.ToInt32(value);

    public static bool Is<T>(this Enum value, T valueToCompare)
    {
      var underlyingType = Enum.GetUnderlyingType(value.GetType());

      if (typeof(T) != value.GetType()) { return false; }

      dynamic valueAsInt = Convert.ChangeType(value, underlyingType);
      dynamic valueToCompareAsInt = Convert.ChangeType(valueToCompare, underlyingType);

      return typeof(T).GetTypeInfo().GetCustomAttribute<FlagsAttribute>() == null ? valueAsInt == valueToCompareAsInt : (valueAsInt & valueToCompareAsInt) == valueToCompareAsInt;
    }

    public static Dictionary<int, string> ToDictionary(Type type)
    {
      if (type == null) { throw new ArgumentNullException(); }

      return Enum.GetValues(type).Cast<Enum>().ToDictionary(x => x.GetValue(), enumValue => enumValue.GetDescription());
    }

    public static Dictionary<int, string> ToDisplayDictionary(Type type)
    {
      if (type == null) { throw new ArgumentNullException(); }

      return Enum.GetValues(type).Cast<Enum>().ToDictionary(GetValue, GetDisplayName);
    }

    public static List<TEnum> ToList<TEnum>() where TEnum : struct => Enum.GetValues(typeof(TEnum)).Cast<TEnum>().ToList();

    private static MemberInfo GetAttributes(Enum value) => value.GetType().GetTypeInfo().GetMember(value.ToString())[0];
  }
}
