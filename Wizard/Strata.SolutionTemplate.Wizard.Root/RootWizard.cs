namespace Strata.SolutionTemplate.Wizard.Root
{
  using System;
  using System.Collections.Generic;
  using System.IO;
  using System.Windows.Forms;

  using EnvDTE80;

  using Microsoft.VisualStudio.TemplateWizard;

  using Form;
  using Utility;
  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class RootWizard : CommonWizard
  {
    private const string UtilityNamespace = "Strata.Utility";

    private string _folderToDelete;
    private string _startupProjectName;

    private DTE2 _dte;
    private Solution2 _solution;
    private SolutionType _solutionType;

    public override void RunFinished()
    {
      VisualStudio.RemoveProjectsFromReleaseBuild(_solution, new List<string>());
      VisualStudio.SetStartupProjectByName(_dte, _startupProjectName);
      VisualStudio.CollapseSolution(_dte);

      _solution.SaveAs(Path.Combine(SolutionDirectory, BaseNamespace));

      Cleanup();
    }

    public override void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      _dte = (DTE2)automationObject;
      _solution = (Solution2)_dte.Solution;

      var dictionary = new Utility.Template.ReplacementDictionary(replacementsDictionary);

      OriginalDestinationDirectory = dictionary.DestinationDirectory;

      _folderToDelete = string.IsNullOrEmpty(dictionary.SpecifiedSolutionName) ? dictionary.DestinationDirectory : FileSystem.GetParentPath(dictionary.DestinationDirectory);

      try
      {
        var inputForm = new UserInputForm { DestinationFolder = dictionary.DestinationDirectory, ProjectName = dictionary.SafeProjectName };

        var dialogResult = inputForm.ShowDialog();

        // Send user back to project selection if the "Cancel" button is clicked or something else went awry.
        if (dialogResult != DialogResult.OK) { throw new WizardBackoutException(); }

        Directory.Delete(dictionary.DestinationDirectory, true);

        _solutionType = inputForm.SolutionType;

        BaseNamespace = inputForm.Namespace;
        DefaultClassName = inputForm.DefaultClassName;
        IncludeDatabaseProject = inputForm.IncludeDatabaseProject;
        IncludeTestProject = inputForm.IncludeTestProject;
        NewSolutionName = inputForm.ProjectName;
        SolutionDirectory = dictionary.DestinationDirectory.Replace(dictionary.SafeProjectName, BaseNamespace);

        Directory.CreateDirectory(SolutionDirectory);

        var businessProjectName = $"{BaseNamespace}.{BusinessWizard.ProjectTypeAlias}";
        var databaseConnectionString = inputForm.DatabaseConnectionString;
        var dataInterfaceProjectName = $"{BaseNamespace}.{DataInterfaceWizard.ProjectTypeAlias}";
        var dataProjectName = $"{BaseNamespace}.{DataWizard.ProjectTypeAlias}";
        var domainProjectName = $"{BaseNamespace}.{DomainWizard.ProjectTypeAlias}";
        var interfaceProjectName = $"{BaseNamespace}.{DomainInterfaceWizard.ProjectTypeAlias}";

        ConfigureSolutionByType(BaseNamespace);

        ConfigureWizards(businessProjectName, databaseConnectionString, dataInterfaceProjectName, dataProjectName, interfaceProjectName, domainProjectName, UtilityNamespace);

        replacementsDictionary.Set(ReplacementKey.BusinessProjectName, businessProjectName)
                              .Set(ReplacementKey.BusinessTestProjectName, $"{BaseNamespace}.{BusinessTestWizard.ProjectTypeAlias}")
                              .Set(ReplacementKey.DatabaseProjectName, $"{BaseNamespace}.{DatabaseWizard.ProjectTypeAlias}")
                              .Set(ReplacementKey.DataInterfaceProjectName, dataInterfaceProjectName)
                              .Set(ReplacementKey.DataProjectName, $"{BaseNamespace}.{DataWizard.ProjectTypeAlias}")
                              .Set(ReplacementKey.DestinationDirectory, SolutionDirectory)
                              .Set(ReplacementKey.DomainProjectName, $"{BaseNamespace}.{DomainWizard.ProjectTypeAlias}")
                              .Set(ReplacementKey.DomainInterfaceProjectName, $"{BaseNamespace}.{DomainInterfaceWizard.ProjectTypeAlias}")
                              .Set(ReplacementKey.MvcProjectName, $"{BaseNamespace}.{MvcWizard.ProjectTypeAlias}")
                              .Set(ReplacementKey.ProjectName, BaseNamespace)
                              .Set(ReplacementKey.SafeProjectName, BaseNamespace)
                              .Set(ReplacementKey.SolutionDirectory, SolutionDirectory)
                              .Set(ReplacementKey.UtilityNamespace, UtilityNamespace)
                              .Set(ReplacementKey.WebApiProjectName, $"{BaseNamespace}.{WebApiWizard.ProjectTypeAlias}");
      }
      catch (Exception)
      {
        // Clean up the template that was written to disk
        Cleanup();

        throw;
      }
    }

    private void Cleanup()
    {
      if (Directory.Exists(_folderToDelete))
      {
        Directory.Delete(_folderToDelete, true);
      }
    }

    private static void ConfigureWizards(string businessProjectName,
                                         string databaseConnectionString,
                                         string dataInterfaceProjectName,
                                         string dataProjectName,
                                         string domainInterfaceProjectName,
                                         string domainProjectName,
                                         string utilityNamespace)
    {
      BusinessTestWizard.BusinessProjectName = businessProjectName;
      BusinessTestWizard.DataInterfaceProjectName = dataInterfaceProjectName;
      BusinessTestWizard.DomainInterfaceProjectName = domainInterfaceProjectName;
      BusinessTestWizard.DomainProjectName = domainProjectName;

      BusinessWizard.DataProjectName = dataProjectName;
      BusinessWizard.DomainInterfaceProjectName = domainInterfaceProjectName;

      DatabaseWizard.DatabaseConnectionString = databaseConnectionString;

      DataInterfaceWizard.DomainInterfaceProjectName = domainInterfaceProjectName;

      DataWizard.DataInterfaceProjectName = dataInterfaceProjectName;
      DataWizard.DomainInterfaceProjectName = domainInterfaceProjectName;
      DataWizard.DomainProjectName = domainProjectName;
      DataWizard.UtilityNamespace = utilityNamespace;

      DomainWizard.DatabaseConnectionString = databaseConnectionString;
      DomainWizard.DomainInterfaceProjectName = domainInterfaceProjectName;
      DomainWizard.UtilityNamespace = utilityNamespace;

      MvcWizard.BusinessProjectName = businessProjectName;

      UtilityAutoMapperWizard.UtilityNamespace = utilityNamespace;

      WebApiWizard.BusinessProjectName = businessProjectName;
    }

    private void ConfigureSolutionByType(string baseNamespace)
    {
      BusinessTestWizard.Skip = !IncludeTestProject;
      DatabaseWizard.Skip = !IncludeDatabaseProject;

      switch (_solutionType)
      {
        case SolutionType.MvcWebsite:
          _startupProjectName = $"{baseNamespace}.{MvcWizard.ProjectTypeAlias}";

          MvcWizard.Skip = false;
          WebApiWizard.Skip = true;
          break;

        case SolutionType.WebApi:
          _startupProjectName = $"{baseNamespace}.{WebApiWizard.ProjectTypeAlias}";

          MvcWizard.Skip = true;
          WebApiWizard.Skip = false;
          break;
      }
    }
  }
}
