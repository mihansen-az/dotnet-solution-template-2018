namespace Strata.SolutionTemplate.Wizard
{
  using System.Collections.Generic;

  using Microsoft.VisualStudio.TemplateWizard;

  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class MvcWizard : CommonWizard
  {
    public const string ProjectTypeAlias = "Web";

    public MvcWizard()
    {
      ProjectTypeName = ProjectTypeAlias;
    }

    public static string BusinessProjectName { get; set; }

    public static bool Skip { get; set; }

    public override void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      if (Skip) { throw new WizardCancelledException("Skipping this project based on solution type selection"); }

      base.RunStarted(automationObject, replacementsDictionary, runKind, customParams);

      replacementsDictionary.Set(ReplacementKey.BusinessProjectName, BusinessProjectName);
    }
  }
}
