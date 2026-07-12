using Lion.AbpPro.BookManagement.Books.Dto;
using Lion.AbpPro.BookManagement.Books;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Application.Dtos;
using Lion.AbpPro.Extension.Customs.Dtos;

namespace Lion.AbpPro.BookManagement.Books
{
    public interface IBookAppService : IApplicationService
    {

        /// <summary>
        /// 新增用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<BookDto> CreateAsync(CreateBookDto input);
        /// <summary>
        /// 分页查询书籍
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<PagedResultDto<BookDto>> GetPagingListAsync(PagingBookListInput input);

        /// <summary>
        /// 更新书籍
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<BookDto> UpdateAsync(UpdateBookDto input);

        /// <summary>
        /// 删除书籍
        /// </summary>
        Task DeleteAsync(IdInput input);


    }
}
