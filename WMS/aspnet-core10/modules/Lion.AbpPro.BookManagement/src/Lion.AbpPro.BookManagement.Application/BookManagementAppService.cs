using Lion.AbpPro.BookManagement.Localization;
using Volo.Abp.Application.Services;

namespace Lion.AbpPro.BookManagement;

public abstract class BookManagementAppService : ApplicationService
{
    protected BookManagementAppService()
    {
        LocalizationResource = typeof(BookManagementResource);
        ObjectMapperContext = typeof(BookManagementApplicationModule);
    }
}
