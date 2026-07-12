using Lion.AbpPro.BookManagement.Books.Dto;
using Lion.AbpPro.BookManagement.Permissions;
using Lion.AbpPro.Extension.Customs.Dtos;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace Lion.AbpPro.BookManagement.Books
{
    [Authorize(BookManagementPermissions.BookManagement.Default)]
    public class BookAppService : BookManagementAppService,
         IBookAppService //implement the IBookAppService
    {
        //private readonly IRepository<Book, Guid> _bookRepository;
        /// <summary>
        ///  注意 为了快速直接注入仓库层 规范上是不允许的
        ///  这里注入仓储也只是为了查询分页
        ///  如果是其他的操作全部通过对应manger进行操作
        /// </summary>
        private readonly IBookRepository _bookRepository;
        private readonly BookManager _bookManagement;
        public BookAppService(IBookRepository bookRepository, BookManager bookManagement)
        {
            _bookRepository = bookRepository;
            _bookManagement = bookManagement;
            //_bookManager = bookManager;
            //GetPolicyName = BookStorePermissions.Books.Default;
            //GetListPolicyName = BookStorePermissions.Books.Default;
            //CreatePolicyName = BookStorePermissions.Books.Create;
            //UpdatePolicyName = BookStorePermissions.Books.Edit;
            //DeletePolicyName = BookStorePermissions.Books.Delete;
        }
        [Authorize(BookManagementPermissions.BookManagement.Create)]
        public async Task<BookDto> CreateAsync(CreateBookDto input)
        {
            //var bookEntity = base.ObjectMapper.Map<CreateBookDto, Book>(input);
            //var book=  await _bookRepository.InsertAsync(bookEntity);
            var book = await _bookManagement.CreateAsync(input.Name,input.Type,input.PublishDate,input.Price);
            return  base.ObjectMapper.Map<Book, BookDto>(book);
        }

        public async Task<PagedResultDto<BookDto>> GetPagingListAsync(PagingBookListInput input)
        {

            var result = new PagedResultDto<BookDto>();
            var totalCount = await _bookRepository.GetPagingCountAsync(input.Filter);
            result.TotalCount = totalCount;
            if (totalCount <= 0) return result;

            var entities = await _bookRepository.GetPagingListAsync(input.Filter, input.PageSize,
                input.SkipCount, false);
            result.Items = ObjectMapper.Map<List<Book>, List<BookDto>>(entities);

            return result;
        }

        /// <summary>
        /// 更新用户
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Authorize(BookManagementPermissions.BookManagement.Update)]
        public virtual async Task<BookDto> UpdateAsync(UpdateBookDto input)
        {
            var book= await _bookManagement.UpdateAsync(input.Id,input.Name,input.Type,input.PublishDate,input.Price);
            return base.ObjectMapper.Map<Book, BookDto>(book);
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        [Authorize(BookManagementPermissions.BookManagement.Delete)]
        public virtual async Task DeleteAsync(IdInput input)
        {
            await _bookManagement.DeleteAsync(input.Id);
            //await _bookRepository.DeleteAsync(input.Id);
        }
    }
}
