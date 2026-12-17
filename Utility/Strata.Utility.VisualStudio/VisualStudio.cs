namespace Strata.Utility
{
  using System;
  using System.Collections.Generic;
  using System.IO;
  using System.Linq;
  using System.Threading.Tasks;
  using System.Timers;
  using System.Xml.Linq;

  using EnvDTE;
  using EnvDTE80;

  public static class VisualStudio
  {
    private const int MinTimeForProjectToReleaseFileLock = 700;
    private const int RepeatCount = 10;
    private const int TimerInterval = 5000;

    private const string DirectoryExists = "The wizard encountered an existing folder with the same name as one about to be created: '{0}'";
    private const string FileNotFound = "Couldn't find source path \"{0}\" to move";
    private const string PathItemId = "Path";
    private const string ProjectReferenceHintPathName = "HintPath";
    private const string SolutionSuffix = ".sln";

    private static int _tickCount;

    private static Timer _timer;

    public static void CloseAllDocuments(DTE dte) => dte.ExecuteCommand(Constants.CloseAllDocumentsCommand);

    /// <summary>
    /// This will collapse the solution in the "Solution Explorer" window referenced in the given DTE.
    /// </summary>
    /// <param name="dte">DTE (Development Tools Extensibility) object</param>
    public static void CollapseSolution(_DTE dte)
    {
      if (dte?.Windows == null) { return; }

      if (!(dte.Windows.Item(EnvDTE.Constants.vsext_wk_SProjectWindow).Object is UIHierarchy solutionExplorer) || solutionExplorer.UIHierarchyItems.Count == 0) { return; }

      var rootNode = solutionExplorer.UIHierarchyItems.Item(1);

      rootNode.DTE.SuppressUI = true;

      foreach (var item in rootNode.UIHierarchyItems.Cast<UIHierarchyItem>().Where(item => item.UIHierarchyItems.Expanded))
      {
        Collapse(item);
      }

      rootNode.Select(vsUISelectionType.vsUISelectionTypeSelect);
      rootNode.DTE.SuppressUI = false;
    }

    /// <summary>
    /// <para>
    /// This method will attempt to delete a directory up to ten times and if it fails, it will add an error to the
    /// "Error List" window indicating that.
    /// </para>
    /// <para>
    /// History:
    /// Due to a "feature" of Visual Studio, when creating templates there is an extra folder added to the heirarchy containing
    /// the name of the project.  In order to delete the folder, add a call to this method from the "Run Finished" method:
    /// </para>
    /// <code>
    /// public void RunFinished()
    /// {
    ///   VisualStudio.DeleteFolder(_destinationDirectory);
    /// }    
    /// </code>
    /// </summary>
    /// <param name="destinationDirectory">Directory name with complete path to delete</param>
    public static void DeleteFolder(string destinationDirectory)
    {
      if (Directory.Exists(destinationDirectory))
      {
        Directory.Delete(destinationDirectory);
      }

      _timer = new Timer(TimerInterval);

      _timer.Elapsed += (sender, e) => TryToDeleteFolder(destinationDirectory);
      _timer.AutoReset = true;
      _timer.Enabled = true;
    }

    /// <summary>
    /// This is just an abstraction to return the solution from the automation object coming from the "Run Start" 
    /// method template wizard
    /// </summary>
    /// <param name="automationObject">DTE object</param>
    /// <returns>Solution object</returns>
    public static Solution2 GetSolutionFromAutomationObject(object automationObject) => (Solution2)((DTE)automationObject).Solution;

    public static Dictionary<string, string> GetSolutionProperties(Solution2 solution)
    {
      var result = new Dictionary<string, string>();

      foreach (Property property in solution.Properties)
      {
        try
        {
          result.Add(property.Name, property.Value.ToString());
        }
        catch (Exception)
        {
          // Ignore, value is unavailable
          result.Add(property.Name, "Error retrieving value");
        }
      }

      return result;
    }

    /// <summary>
    /// This gets the solution name from an unaltered destination path
    /// </summary>
    /// <param name="destinationPath">Destination path as defined in the replacement dictionary</param>
    /// <returns>Solution name with suffix</returns>
    public static string GetSolutionName(string destinationPath) => Path.GetFileName(Path.GetDirectoryName(destinationPath)) + SolutionSuffix;

    /// <summary>
    /// This method moves a project from one directory to another
    /// </summary>
    /// <param name="solutionName">Solution name</param>
    /// <param name="solution">Solution object</param>
    /// <param name="destinationPath">Destination path</param>
    /// <param name="project">Project object</param>
    /// <returns>Project in new location</returns>
    public static Project MoveProjectTo(string solutionName, Solution2 solution, string destinationPath, Project project)
    {
      return MoveProjectTo(solutionName, solution, destinationPath, project, null);
    }

    public static void RemoveProjectsFromReleaseBuild(Solution2 solution, List<string> projectNames)
    {
      const string ReleaseBuildName = "Release";

      var solutionContexts = solution.SolutionBuild.SolutionConfigurations.Item(ReleaseBuildName).SolutionContexts;

      for (var i = 1; i <= solutionContexts.Count; i++)
      {
        var solutionContextItem = solutionContexts.Item(i);

        var projectName = GetProjectNameFromSolutionContextItem(solutionContextItem);

        if (projectNames.Contains(projectName))
        {
          solutionContexts.Item(i).ShouldBuild = false;
        }
      }
    }

    /// <summary>
    /// Set the startup project for a solution by name
    /// </summary>
    /// <param name="dte">DTE object containing solution</param>
    /// <param name="projectName">Startup project name</param>
    public static void SetStartupProjectByName(DTE2 dte, string projectName) => dte.Solution.Properties.Item(Constants.StartupProjectKey).Value = projectName;

    private static void Collapse(UIHierarchyItem hierarchyItem)
    {
      foreach (var item in hierarchyItem.UIHierarchyItems.Cast<UIHierarchyItem>().Where(item => item.UIHierarchyItems.Expanded && item.UIHierarchyItems.Count > 0))
      {
        Collapse(item);
      }

      hierarchyItem.UIHierarchyItems.Expanded = false;
    }

    private static string GetProjectNameFromSolutionContextItem(SolutionContext solutionContextItem)
    {
      var projectName = solutionContextItem.ProjectName;

      var projectFileName = string.Empty;

      var startIndex = projectName.LastIndexOf("\\", StringComparison.Ordinal) + 1;

      if (projectName.Length > startIndex)
      {
        projectFileName = projectName.Substring(startIndex);
      }

      return projectFileName.Substring(0, projectFileName.LastIndexOf(".", StringComparison.Ordinal));
    }

    private static string GetSolutionFileFullName(_Solution solution) => solution.Properties.Item(PathItemId).Value.ToString();

    private static string GetSolutionRootPath(_Solution solution) => GetSolutionFileFullName(solution).Replace(SolutionSuffix, string.Empty);

    private static Project MoveProjectTo(string solutionName, Solution2 solution, string destinationPath, Project project, string solutionFolderName)
    {
      var projectName = project.Name;
      var sourcePath = Path.GetDirectoryName(project.FullName);
      var projectSuffix = Path.GetExtension(project.FileName);

      if (!Directory.Exists(sourcePath)) { throw new ApplicationException(string.Format(FileNotFound, sourcePath)); }

      solution.Remove(project);

      // Give the solution time to release the lock on the project file
      Task.Delay(MinTimeForProjectToReleaseFileLock).Wait();

      var targetPath = Path.Combine(GetSolutionRootPath(solution), solutionName, destinationPath, projectName);

      if (Path.GetFileName(Path.GetDirectoryName(sourcePath)) == Path.GetFileName(targetPath))
      {
        FileSystem.MoveAllChildrenToTargetFolder(sourcePath, targetPath);
      }
      else
      {
        if (Directory.Exists(targetPath))
        {
          throw new IOException(string.Format(DirectoryExists, targetPath));
        }

        Directory.Move(sourcePath, targetPath);
      }

      if (!string.IsNullOrEmpty(solutionFolderName))
      {
        var solutionFolder = (SolutionFolder)solution.AddSolutionFolder(solutionFolderName).Object;

        return solutionFolder.AddFromFile(Path.Combine(targetPath, projectName) + projectSuffix);
      }

      var projectFilePath = Path.Combine(targetPath, projectName) + projectSuffix;

      UpdateProjectReferenceHintPaths(projectFilePath);

      FileSystem.DeleteFolderWhenEmpty(Path.GetDirectoryName(sourcePath));

      return solution.AddFromFile(projectFilePath);
    }

    private static void StopTimer()
    {
      _timer.Enabled = false;
      _timer.Dispose();
    }

    private static void TryToDeleteFolder(string destinationDirectory)
    {
      if (Directory.Exists(destinationDirectory))
      {
        Directory.Delete(destinationDirectory);

        _tickCount++;

        if (_tickCount > RepeatCount) { StopTimer(); }
      }
      else
      {
        StopTimer();
      }
    }

    private static void UpdateProjectReferenceHintPaths(string projectFilePath)
    {
      if (!File.Exists(projectFilePath)) { return; }

      var xdocument = XDocument.Load(projectFilePath);
      var projectPath = Path.GetDirectoryName(projectFilePath) ?? string.Empty;

      foreach (var descendant in xdocument.Descendants().Where(e => e.Name.LocalName == ProjectReferenceHintPathName && !File.Exists(Path.Combine(projectPath, e.Value))))
      {
        descendant.Value = descendant.Value.Substring(descendant.Value.IndexOf(Path.DirectorySeparatorChar, 1) + 1);
      }

      xdocument.Save(projectFilePath);
    }
  }
}
