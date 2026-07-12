using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace Lion.AbpPro.BookManagement;

[DependsOn(
    typeof(BookManagementDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class BookManagementApplicationContractsModule : AbpModule
{

}
