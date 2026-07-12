using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Swashbuckle.AspNetCore.Annotations;
using Lion.AbpPro.BookManagement.Books.Dto;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;

namespace Lion.AbpPro.BookManagement.Books
{
    [Route("Books")]
    public class BooksController : BookManagementController, IBookAppService
    {
        private readonly IBookAppService _bookAppService;

        public BooksController(IBookAppService bookAppService)
        {
            _bookAppService = bookAppService;
        }

        [HttpPost("create")]
        [SwaggerOperation(summary: "创建书籍", Tags = new[] { "Books" })]
        public async Task<BookDto> CreateAsync(CreateBookDto input)
        {
           return  await _bookAppService.CreateAsync(input);
        }
        [HttpPost("delete")]
        [SwaggerOperation(summary: "删除书籍", Tags = new[] { "Books" })]
        public async Task DeleteAsync(IdInput input)
        {
            await _bookAppService.DeleteAsync(input);
        }

        [HttpPost("page")]
        [SwaggerOperation(summary: "获取清单", Tags = new[] { "Books" })]
        public async Task<PagedResultDto<BookDto>> GetPagingListAsync(PagingBookListInput input)
        {
            return await _bookAppService.GetPagingListAsync(input); ;
        }
        [HttpPost("update")]
        [SwaggerOperation(summary: "删除书籍", Tags = new[] { "Books" })]
        public async Task<BookDto> UpdateAsync(UpdateBookDto input)
        {
            return await _bookAppService.UpdateAsync(input);
        }
    }
}
