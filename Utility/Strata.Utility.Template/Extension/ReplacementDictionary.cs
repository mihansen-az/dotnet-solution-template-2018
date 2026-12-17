namespace Strata.Utility.Template.Extension
{
  using System.Collections.Generic;
  using System.IO;

  using Enum;

  public static class ReplacementDictionary
  {
    public static string Get(this Dictionary<string, string> replacementDictionary, ReplacementKey replacementKey)
    {
      return replacementDictionary[$"${replacementKey.GetId()}$"];
    }

    public static string GetCurrentDestinationDirectory(this Dictionary<string, string> replacementsDictionary)
    {
      var destinationDirectory = replacementsDictionary.Get(ReplacementKey.DestinationDirectory);

      // If specified solution name is empty string, the user unchecked "Create directory for solution"
      if (string.IsNullOrEmpty(replacementsDictionary.Get(ReplacementKey.SpecifiedSolutionName))) { return destinationDirectory; }

      // To make this method idempotent
      replacementsDictionary.Set(ReplacementKey.SpecifiedSolutionName, string.Empty);
      replacementsDictionary.Set(ReplacementKey.DestinationDirectory, FileSystem.GetParentPath(destinationDirectory));

      return replacementsDictionary.Get(ReplacementKey.DestinationDirectory);
    }

    public static string GetNewDestinationDirectory(string currentDestinationDirectory, string projectName)
    {
      return Path.Combine(FileSystem.GetParentPath(currentDestinationDirectory), projectName);
    }

    public static Dictionary<string, string> Set(this Dictionary<string, string> replacementDictionary, ReplacementKey replacementKey, string value)
    {
      replacementDictionary[$"${replacementKey.GetId()}$"] = value;

      return replacementDictionary;
    }

    public static void UpdateDestinationDirectory(this Dictionary<string, string> replacementsDictionary, string projectName)
    {
      var currentDestinationDirectory = GetCurrentDestinationDirectory(replacementsDictionary);

      var newDestinationDirectory = GetNewDestinationDirectory(currentDestinationDirectory, projectName);

      Directory.Move(currentDestinationDirectory, newDestinationDirectory);

      replacementsDictionary.Set(ReplacementKey.DestinationDirectory, newDestinationDirectory);
    }
  }
}
