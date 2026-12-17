namespace Business.Test
{
  using Xunit;

  using Mock;

  public class DemoTest
  {
    [Fact]
    public void GetIdShouldReturnOne()
    {
      Demo.DemoData = new DemoMock();

      Assert.Equal(1, Demo.GetId());
    }

    [Fact]
    public void GetDemoObjectShouldReturnMockObject()
    {
      Demo.DemoData = new DemoMock();

      var mockObject = Demo.GetObject();

      Assert.Equal(1, mockObject.Id);
      Assert.Equal("Mock Object", mockObject.Name);
    }
  }
}
