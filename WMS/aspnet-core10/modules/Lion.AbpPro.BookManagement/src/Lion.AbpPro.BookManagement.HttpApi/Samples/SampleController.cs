using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;

namespace Lion.AbpPro.BookManagement.Samples;

[Area(BookManagementRemoteServiceConsts.ModuleName)]
[RemoteService(Name = BookManagementRemoteServiceConsts.RemoteServiceName)]
[Route("api/BookManagement/sample")]
public class SampleController : BookManagementController, ISampleAppService
{
    private readonly ISampleAppService _sampleAppService;

    public SampleController(ISampleAppService sampleAppService)
    {
        _sampleAppService = sampleAppService;
    }

    [HttpGet]
    public async Task<BookSampleDto> GetAsync()
    {
        return await _sampleAppService.GetAsync();
    }

    [HttpGet]
    [Route("authorized")]
    [Authorize]
    public async Task<BookSampleDto> GetAuthorizedAsync()
    {
        return await _sampleAppService.GetAsync();
    }
}
