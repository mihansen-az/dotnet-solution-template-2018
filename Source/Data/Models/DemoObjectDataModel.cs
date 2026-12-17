namespace Data.Models
{
  using Strata.Utility.AutoMapper;

  using Domain.Interface;

  public class DemoObjectDataModel : IDemoObject, IMapTo<Domain.DemoObject>
  {
    public int Id { get; set; }

    public string Name { get; set; }
  }
}
