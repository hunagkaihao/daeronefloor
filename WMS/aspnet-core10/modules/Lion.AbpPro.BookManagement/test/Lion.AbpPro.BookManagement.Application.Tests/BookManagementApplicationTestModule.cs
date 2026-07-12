using Volo.Abp.Modularity;

namespace Lion.AbpPro.BookManagement;

[DependsOn(
    typeof(BookManagementApplicationModule),
    typeof(BookManagementDomainTestModule)
    )]
public class BookManagementApplicationTestModule : AbpModule
{

}
