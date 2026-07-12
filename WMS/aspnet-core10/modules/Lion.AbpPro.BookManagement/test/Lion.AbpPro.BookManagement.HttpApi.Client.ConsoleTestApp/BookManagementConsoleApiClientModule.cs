using Volo.Abp.Autofac;
using Volo.Abp.Http.Client.IdentityModel;
using Volo.Abp.Modularity;

namespace Lion.AbpPro.BookManagement;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(BookManagementHttpApiClientModule),
    typeof(AbpHttpClientIdentityModelModule)
    )]
public class BookManagementConsoleApiClientModule : AbpModule
{

}
