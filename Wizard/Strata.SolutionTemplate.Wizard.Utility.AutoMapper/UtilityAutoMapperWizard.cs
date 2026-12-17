namespace Strata.SolutionTemplate.Wizard
{
  using System.Collections.Generic;

  using Microsoft.VisualStudio.TemplateWizard;

  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class UtilityAutoMapperWizard : CommonWizard
  {
    public const string ProjectTypeAlias = "Utility.AutoMapper";

    public UtilityAutoMapperWizard()
    {
      ProjectTypeName = ProjectTypeAlias;
    }

    public static string UtilityNamespace { get; set; }

    public override void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      base.RunStarted(automationObject, replacementsDictionary, runKind, customParams);

      replacementsDictionary.Set(ReplacementKey.UtilityNamespace, UtilityNamespace);
    }
  }
}
