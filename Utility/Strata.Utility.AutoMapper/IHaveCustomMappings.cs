using IMapperConfigurationExpression = AutoMapper.IMapperConfigurationExpression;

namespace Strata.Utility.AutoMapper
{
  public interface IHaveCustomMappings
  {
    void CreateMappings(IMapperConfigurationExpression configuration);
  }
}