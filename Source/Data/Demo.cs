namespace Data
{
  using AutoMapper;

  using Domain;
  using Domain.Interface;
  using Interface;
  using Models;

  public class Demo : IDemo
  {
    public IDemoObject GetDemoObject()
    {
      return Mapper.Map<DemoObject>(new DemoObjectDataModel { Id = 3, Name = "Generic DemoObject name" });
    }

    public int GetId()
    {
      return 5;
    }
  }
}
