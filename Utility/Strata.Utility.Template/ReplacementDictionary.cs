namespace Strata.Utility.Template
{
  using System.Collections.Generic;

  using Enum;
  using Extension;

  public class ReplacementDictionary : Dictionary<string, string>
  {
    public ReplacementDictionary(IDictionary<string, string> dictionary) : base(dictionary) { }

    public string DestinationDirectory => this.Get(ReplacementKey.DestinationDirectory);

    public string SafeProjectName => this.Get(ReplacementKey.SafeProjectName);

    public string SolutionDirectory => this.Get(ReplacementKey.SolutionDirectory);

    public string SpecifiedSolutionName => this.Get(ReplacementKey.SpecifiedSolutionName);

    public string NewDestinationDirectory(string newSolutionName)
    {
      return Extension.ReplacementDictionary.GetNewDestinationDirectory(FileSystem.GetParentPath(this.GetCurrentDestinationDirectory()), newSolutionName);
    }
  }
}
