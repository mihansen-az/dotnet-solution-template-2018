namespace $basenamespace$.Business
{
  using Data.Interface;
  using Domain.Interface;

  public static class $defaultclassname$
  {
    public static I$defaultclassname$ $defaultclassname$Data = new Data.$defaultclassname$();

    public static int GetId()
    {
      return $defaultclassname$.GetId();
    }

    public static I$defaultclassname$Object GetObject()
    {
      return $defaultclassname$Data.Get$defaultclassname$Object();
    }
  }
}
