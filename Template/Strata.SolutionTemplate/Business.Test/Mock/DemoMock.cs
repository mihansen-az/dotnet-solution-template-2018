namespace $basenamespace$.Business.Test.Mock
{
  using Data.Interface;
  using Domain;
  using Domain.Interface;

  public class $defaultclassname$Mock : I$defaultclassname$
  {
    public I$defaultclassname$Object Get$defaultclassname$Object()
    {
      return new $defaultclassname$Object { Id = 1, Name = "Mock Object" };
    }

    public int GetId()
    {
      return 1;
    }
  }
}
