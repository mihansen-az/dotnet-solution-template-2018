namespace Strata.SolutionTemplate.Wizard
{
  using System.Collections.Generic;

  using Microsoft.VisualStudio.TemplateWizard;

  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class DataWizard : CommonWizard
  {
    public const string ProjectTypeAlias = "Data";

    public DataWizard()
    {
      ProjectTypeName = "Data";
    }

    public static string DataInterfaceProjectName { get; set; }

    public static string DomainInterfaceProjectName { get; set; }

    public static string DomainProjectName { get; set; }

    public static string UtilityNamespace { get; set; }

    public override void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      base.RunStarted(automationObject, replacementsDictionary, runKind, customParams);

      replacementsDictionary.Set(ReplacementKey.DataInterfaceProjectName, DataInterfaceProjectName)
                            .Set(ReplacementKey.DomainInterfaceProjectName, DomainInterfaceProjectName)
                            .Set(ReplacementKey.DomainProjectName, DomainProjectName)
                            .Set(ReplacementKey.UtilityNamespace, UtilityNamespace);
    }
  }
}
