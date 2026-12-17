namespace Strata.SolutionTemplate.Wizard
{
  using System.Collections.Generic;

  using Microsoft.VisualStudio.TemplateWizard;

  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class DataInterfaceWizard : CommonWizard
  {
    public const string ProjectTypeAlias = "Data.Interface";

    public DataInterfaceWizard()
    {
      ProjectTypeName = ProjectTypeAlias;
    }

    public static string DomainInterfaceProjectName { get; set; }

    public override void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      base.RunStarted(automationObject, replacementsDictionary, runKind, customParams);

      replacementsDictionary.Set(ReplacementKey.DomainInterfaceProjectName, DomainInterfaceProjectName);
    }
  }
}
