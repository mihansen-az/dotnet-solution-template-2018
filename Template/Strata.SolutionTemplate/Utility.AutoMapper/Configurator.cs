using IMapperConfigurationExpression = AutoMapper.IMapperConfigurationExpression;
using IProfileExpression = AutoMapper.IProfileExpression;
using MemberList = AutoMapper.MemberList;

namespace $utilitynamespace$.AutoMapper
{
  using System;
  using System.Collections.Generic;
  using System.Linq;
  using System.Reflection;

  public static class Configurator
  {
    public static IEnumerable<Type> GetTypesToMap(Assembly target, string rootNamespace) => GetTypesFromAssemblies(GetAssembliesToLoad(target, rootNamespace));

    public static void Load(IMapperConfigurationExpression config, IEnumerable<Type> types)
    {
      var enumerable = types as IList<Type> ?? types.ToList();

      LoadIMapFromMappings(config, enumerable);
      LoadIMapToMappings(config, enumerable);
      LoadCustomMappings(config, enumerable);
    }

    private static bool FilterTypesForMapping(Type iMapType, Type sourceType, Type sourceInterfaceType) 
      => sourceInterfaceType.GetTypeInfo().IsGenericType
             && sourceInterfaceType.GetGenericTypeDefinition() == iMapType
             && !sourceType.GetTypeInfo().IsAbstract
             && !sourceType.GetTypeInfo().IsInterface;

    private static List<Assembly> GetAssemblies(List<Assembly> allAssemblies, Assembly target, string rootNamespace)
    {
      var assemblies = target.GetReferencedAssemblies().Select(LoadAssembly).Where(x => x != null && IsCompanyAssembly(x, rootNamespace) && !allAssemblies.Contains(x)).ToList();

      allAssemblies.AddRange(assemblies);

      foreach (var localAssembly in assemblies)
      {
        GetAssemblies(allAssemblies, localAssembly, rootNamespace);
      }

      return allAssemblies;
    }

    private static IEnumerable<Assembly> GetAssembliesToLoad(Assembly target, string rootNamespace)
    {
      var assembliesToLoad = GetAssemblies(new List<Assembly> { target }, target, rootNamespace);

      assembliesToLoad.Add(target);

      return assembliesToLoad;
    }

    private static TypeDetail GetTypeDetail(Type x, Type y) => new TypeDetail(y.GetGenericArguments().Any() ? y.GetGenericArguments()[0] : null, x, y);

    private static IEnumerable<Type> GetTypesFromAssemblies(IEnumerable<Assembly> assembliesToLoad) => assembliesToLoad.SelectMany(a => a.GetExportedTypes());

    private static bool IsCompanyAssembly(ICustomAttributeProvider assembly, string rootNamespace) 
      => assembly.GetCustomAttributes(typeof(AssemblyCompanyAttribute), false).OfType<AssemblyCompanyAttribute>().Any(attr => attr.Company.StartsWith(rootNamespace));

    private static Assembly LoadAssembly(AssemblyName assemblyName)
    {
      Assembly assembly = null;

      try
      {
        assembly = Assembly.Load(assemblyName);
      }
      catch (Exception e)
      {
        // Some assemblies are referenced but may not exist because they aren't used.
        Console.WriteLine(e.Message);
      }

      return assembly;
    }

    private static void LoadCustomMappings(IMapperConfigurationExpression config, IEnumerable<Type> types)
    {
      var maps = types.SelectMany(x => x.GetInterfaces(), GetTypeDetail)
                       .Where(x => typeof(IHaveCustomMappings).IsAssignableFrom(x.Source) && !x.Source.GetTypeInfo().IsAbstract && !x.Source.GetTypeInfo().IsInterface)
                       .Select(x => (IHaveCustomMappings)Activator.CreateInstance(x.Source))
                       .ToList();

      foreach (var map in maps)
      {
        map.CreateMappings(config);
      }
    }

    private static void LoadIMapFromMappings(IProfileExpression config, IEnumerable<Type> types) => LoadIMapMappings(config, types, typeof(IMapFrom<>), true);

    private static void LoadIMapMappings(IProfileExpression config, IEnumerable<Type> types, Type iMapType, bool switchSourceDest = false)
    {
      var maps = types.SelectMany(x => x.GetInterfaces(), GetTypeDetail)
                      .Where(x => FilterTypesForMapping(iMapType, x.Source, x.SourceInterface))
                      .ToList();

      foreach (var map in maps)
      {
        if (switchSourceDest)
        {
          config.CreateMap(map.Destination, map.Source, MemberList.None);
        }
        else
        {
          config.CreateMap(map.Source, map.Destination, MemberList.None);
        }
      }
    }

    private static void LoadIMapToMappings(IProfileExpression config, IEnumerable<Type> types) => LoadIMapMappings(config, types, typeof(IMapTo<>));

    private class TypeDetail
    {
      public TypeDetail(Type destination, Type source, Type sourceInterface)
      {
        Destination = destination;
        Source = source;
        SourceInterface = sourceInterface;
      }

      public Type Destination { get; }

      public Type Source { get; }

      public Type SourceInterface { get; }
    }
  }
}