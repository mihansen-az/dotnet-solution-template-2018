namespace $basenamespace$.Business.Test
{
  using Xunit;

  using $basenamespace$.Business.Test.Mock;

  public class $defaultclassname$Test
  {
    [Fact]
    public void GetIdShouldReturnOne()
    {
      $defaultclassname$.$defaultclassname$Data = new $defaultclassname$Mock();

      Assert.Equal(1, $defaultclassname$.GetId());
    }

    [Fact]
    public void Get$defaultclassname$ObjectShouldReturnMockObject()
    {
      $defaultclassname$.$defaultclassname$Data = new $defaultclassname$Mock();

      var mockObject = $defaultclassname$.GetObject();

      Assert.Equal(1, mockObject.Id);
      Assert.Equal("Mock Object", mockObject.Name);
    }
  }
}
