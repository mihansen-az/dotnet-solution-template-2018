namespace $basenamespace$.Data
{
  using AutoMapper;

  using Domain;
  using Domain.Interface;
  using Interface;
  using Models;

  public class $defaultclassname$ : I$defaultclassname$
  {
    public I$defaultclassname$Object Get$defaultclassname$Object()
    {
      return Mapper.Map<$defaultclassname$Object>(new $defaultclassname$ObjectDataModel { Id = 3, Name = "Generic DemoObject name" });
    }

    public int GetId()
    {
      return 5;
    }
  }
}
