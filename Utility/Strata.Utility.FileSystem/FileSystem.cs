namespace Strata.Utility
{
  using System.IO;

  public static class FileSystem
  {
    private const string DirectoryWildcard = "*";
    private const string FileWildcard = "*.*";

    public static void DeleteFolderWhenEmpty(string sourcePath)
    {
      if (Directory.Exists(sourcePath) && Directory.GetFiles(sourcePath).Length == 0 && Directory.GetDirectories(sourcePath).Length == 0)
      {
        Directory.Delete(sourcePath);
      }
    }

    public static string GetParentPath(string destinationDirectory)
    {
      return Path.GetDirectoryName(destinationDirectory) ?? string.Empty;
    }

    public static void MoveAllChildrenToTargetFolder(string sourcePath, string destinationPath)
    {
      foreach (var directoryPath in Directory.GetDirectories(sourcePath, DirectoryWildcard, SearchOption.AllDirectories))
      {
        Directory.CreateDirectory(directoryPath.Replace(sourcePath, destinationPath));
      }

      foreach (var newPath in Directory.GetFiles(sourcePath, FileWildcard, SearchOption.AllDirectories))
      {
        File.Move(newPath, newPath.Replace(sourcePath, destinationPath));
      }

      Directory.Delete(sourcePath, true);
    }
  }
}
