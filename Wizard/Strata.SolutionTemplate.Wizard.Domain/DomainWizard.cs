namespace Strata.SolutionTemplate.Wizard
{
  using System.Collections.Generic;

  using Microsoft.VisualStudio.TemplateWizard;

  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class DomainWizard : CommonWizard
  {
    public const string ProjectTypeAlias = "Domain";

    public DomainWizard()
    {
      ProjectTypeName = "Domain";
    }

    public static string DatabaseConnectionString { get; set; }

    public static string DomainInterfaceProjectName { get; set; }

    public static string UtilityNamespace { get; set; }

    public override void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      base.RunStarted(automationObject, replacementsDictionary, runKind, customParams);

      replacementsDictionary.Set(ReplacementKey.DatabaseConnectionString, DatabaseConnectionString ?? string.Empty)
                            .Set(ReplacementKey.DomainInterfaceProjectName, DomainInterfaceProjectName)
                            .Set(ReplacementKey.UtilityNamespace, UtilityNamespace);
    }
  }
}
