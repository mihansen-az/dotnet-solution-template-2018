namespace Strata.SolutionTemplate.Wizard
{
  using System.Collections.Generic;

  using Microsoft.VisualStudio.TemplateWizard;

  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class BusinessTestWizard : CommonWizard
  {
    public const string ProjectTypeAlias = "Business.Test";

    public BusinessTestWizard()
    {
      ProjectTypeName = ProjectTypeAlias;
    }

    public static string BusinessProjectName { get; set; }

    public static string DataInterfaceProjectName { get; set; }

    public static string DomainProjectName { get; set; }

    public static string DomainInterfaceProjectName { get; set; }

    public static bool Skip { get; set; }

    public override void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      if (Skip) { throw new WizardCancelledException("Skipping this project based on checkbox selection"); }

      base.RunStarted(automationObject, replacementsDictionary, runKind, customParams);

      replacementsDictionary.Set(ReplacementKey.BusinessProjectName, BusinessProjectName)
                            .Set(ReplacementKey.DataInterfaceProjectName, DataInterfaceProjectName)
                            .Set(ReplacementKey.DomainInterfaceProjectName, DomainInterfaceProjectName)
                            .Set(ReplacementKey.DomainProjectName, DomainProjectName);
    }
  }
}
