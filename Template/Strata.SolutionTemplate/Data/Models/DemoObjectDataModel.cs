namespace $basenamespace$.Data.Models
{
  using $basenamespace$.Domain.Interface;

  using $utilitynamespace$.AutoMapper;

  public class $defaultclassname$ObjectDataModel : I$defaultclassname$Object, IMapTo<Domain.$defaultclassname$Object>
  {
    public int Id { get; set; }

    public string Name { get; set; }
  }
}
