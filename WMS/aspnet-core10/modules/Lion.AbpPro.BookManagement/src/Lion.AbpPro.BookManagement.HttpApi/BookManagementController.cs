using Lion.AbpPro.BookManagement.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace Lion.AbpPro.BookManagement;

public abstract class BookManagementController : AbpControllerBase
{
    protected BookManagementController()
    {
        LocalizationResource = typeof(BookManagementResource);
    }
}
