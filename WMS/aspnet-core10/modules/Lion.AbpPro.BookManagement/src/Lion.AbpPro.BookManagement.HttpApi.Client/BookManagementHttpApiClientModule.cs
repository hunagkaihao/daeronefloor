using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Lion.AbpPro.BookManagement;

[DependsOn(
    typeof(BookManagementApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class BookManagementHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(BookManagementApplicationContractsModule).Assembly,
            BookManagementRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<BookManagementHttpApiClientModule>();
        });

    }
}
