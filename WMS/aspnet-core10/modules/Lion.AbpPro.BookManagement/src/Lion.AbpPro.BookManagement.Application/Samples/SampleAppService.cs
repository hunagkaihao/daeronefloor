using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace Lion.AbpPro.BookManagement.Samples;

public class SampleAppService : BookManagementAppService, ISampleAppService
{
    public Task<BookSampleDto> GetAsync()
    {
        return Task.FromResult(
            new BookSampleDto
            {
                Value = 42
            }
        );
    }

    [Authorize]
    public Task<BookSampleDto> GetAuthorizedAsync()
    {
        return Task.FromResult(
            new BookSampleDto
            {
                Value = 42
            }
        );
    }
}
