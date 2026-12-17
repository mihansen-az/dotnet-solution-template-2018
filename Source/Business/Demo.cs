namespace Business
{
  using Data.Interface;
  using Domain.Interface;

  public static class Demo
  {
    public static IDemo DemoData = new Data.Demo();

    public static int GetId()
    {
      return DemoData.GetId();
    }

    public static IDemoObject GetObject()
    {
      return DemoData.GetDemoObject();
    }
  }
}
