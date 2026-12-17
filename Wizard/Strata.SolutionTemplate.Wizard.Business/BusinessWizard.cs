namespace Strata.SolutionTemplate.Wizard
{
  using System.Collections.Generic;

  using Microsoft.VisualStudio.TemplateWizard;

  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class BusinessWizard : CommonWizard
  {
    public const string ProjectTypeAlias = "Business";

    public BusinessWizard()
    {
      ProjectTypeName = ProjectTypeAlias;
    }

    public static string DataProjectName { get; set; }

    public static string DomainInterfaceProjectName { get; set; }

    public override void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      base.RunStarted(automationObject, replacementsDictionary, runKind, customParams);

      replacementsDictionary.Set(ReplacementKey.DataProjectName, DataProjectName)
                            .Set(ReplacementKey.DomainInterfaceProjectName, DomainInterfaceProjectName);
    }
  }
}
