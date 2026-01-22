using Mapster;

namespace Infrastructure.Configurations.Mapper.Mapster.Configuration
{
    public class MapsterConfig
    {
        public static void Configure()
        {
            TypeAdapterConfig.GlobalSettings.Default.MaxDepth(2);
            TypeAdapterConfig.GlobalSettings.Default.PreserveReference(true);
            TypeAdapterConfig.GlobalSettings.Compile();
        }
    }
}
