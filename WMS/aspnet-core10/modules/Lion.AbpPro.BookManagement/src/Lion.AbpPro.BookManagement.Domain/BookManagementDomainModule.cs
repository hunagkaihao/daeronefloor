using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Lion.AbpPro.BookManagement;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(BookManagementDomainSharedModule)
)]
public class BookManagementDomainModule : AbpModule
{

}
