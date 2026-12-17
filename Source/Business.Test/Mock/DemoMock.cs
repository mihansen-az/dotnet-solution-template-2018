namespace Business.Test.Mock
{
  using Data.Interface;
  using Domain;
  using Domain.Interface;

  public class DemoMock : IDemo
  {
    public IDemoObject GetDemoObject()
    {
      return new DemoObject { Id = 1, Name = "Mock Object" };
    }

    public int GetId()
    {
      return 1;
    }
  }
}
