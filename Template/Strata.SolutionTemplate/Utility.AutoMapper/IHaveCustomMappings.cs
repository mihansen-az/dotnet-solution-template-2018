using IMapperConfigurationExpression = AutoMapper.IMapperConfigurationExpression;

namespace $utilitynamespace$.AutoMapper
{
  public interface IHaveCustomMappings
  {
    void CreateMappings(IMapperConfigurationExpression configuration);
  }
}