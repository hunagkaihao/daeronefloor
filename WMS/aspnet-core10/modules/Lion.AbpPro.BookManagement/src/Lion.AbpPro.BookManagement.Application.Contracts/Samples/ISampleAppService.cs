using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Lion.AbpPro.BookManagement.Samples;

public interface ISampleAppService : IApplicationService
{
    Task<BookSampleDto> GetAsync();

    Task<BookSampleDto> GetAuthorizedAsync();
}
