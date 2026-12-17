namespace Strata.SolutionTemplate.Wizard
{
  using System.Collections.Generic;

  using Microsoft.VisualStudio.TemplateWizard;

  using Utility.Template.Enum;
  using Utility.Template.Extension;

  public class DatabaseWizard : CommonWizard
  {
    public const string ProjectTypeAlias = "Database";

    public DatabaseWizard()
    {
      ProjectTypeName = "Database";
    }

    public static string DatabaseConnectionString { get; set; }

    public static bool Skip { get; set; }

    public override void RunStarted(object automationObject, Dictionary<string, string> replacementsDictionary, WizardRunKind runKind, object[] customParams)
    {
      if (Skip) { throw new WizardCancelledException("Skipping this project based on checkbox selection"); }

      base.RunStarted(automationObject, replacementsDictionary, runKind, customParams);

      replacementsDictionary.Set(ReplacementKey.DatabaseConnectionString, DatabaseConnectionString ?? string.Empty)
                            .Set(ReplacementKey.DatabaseName, Utility.Database.GetDatabaseNameFromConnectionString(DatabaseConnectionString));
    }
  }
}
