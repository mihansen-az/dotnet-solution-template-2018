namespace Strata.SolutionTemplate.Wizard
{
  using System.Collections.Generic;
  using System.IO;

  using EnvDTE;
  using EnvDTE80;

  using Microsoft.VisualStudio.TemplateWizard;

  using Utility;
  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class CommonWizard : IWizard
  {
    protected static string ProjectTypeName;

    private string _solutionName;

    private Solution2 _solution;

    public static string BaseNamespace { get; set; }

    public static string DefaultClassName { get; set; }

    public static bool IncludeDatabaseProject { get; set; }

    public static bool IncludeTestProject { get; set; }

    public static string NewSolutionName { get; set; }

    public static string OriginalDestinationDirectory { get; set; }

    public static string SolutionDirectory { get; set; }

    public void BeforeOpeningFile(ProjectItem projectItem) { }

    public void ProjectFinishedGenerating(Project project)
    {
      if (project != null)
      {
        VisualStudio.MoveProjectTo(_solutionName, _solution, SolutionDirectory, project);
      }
    }

    public void ProjectItemFinishedGenerating(ProjectItem projectItem) { }

    public virtual void RunFinished() { }

    public virtual void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      var dictionary = new Utility.Template.ReplacementDictionary(replacementsDictionary);

      _solution = VisualStudio.GetSolutionFromAutomationObject(automationObject);

      _solutionName = VisualStudio.GetSolutionName(dictionary.DestinationDirectory);

      replacementsDictionary.Set(ReplacementKey.BaseNamespace, BaseNamespace)
                            .Set(ReplacementKey.DefaultClassName, DefaultClassName)
                            .Set(ReplacementKey.DestinationDirectory, Path.Combine(SolutionDirectory, dictionary.SafeProjectName))
                            .Set(ReplacementKey.SolutionDirectory, SolutionDirectory);
    }

    public bool ShouldAddProjectItem(string filePath) => true;
  }
}
