using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;

namespace Lion.AbpPro.BookManagement.Books
{
    public class BookManager : BookDomainService
    {
        private readonly IBookRepository _bookRepository;
        //private readonly IDistributedCache<Book> _cache;//设置缓存

    //    public BookManager(
    //IBookRepository bookRepository,
    //IDistributedCache<BookDto> cache)
    //    {
    //        _bookRepository = bookRepository;
    //        _cache = cache;
    //    }

        public BookManager(
            IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        /// <summary>
        /// 创建字典类型
        /// </summary>
        /// <param name="code"></param>
        /// <param name="displayText"></param>
        /// <param name="description"></param>
        public Task<Book> CreateAsync(string name, BookType type, DateTime publishDate,float price)
        {
            var entity = new Book(GuidGenerator.Create(), name, type, publishDate, price);
            return _bookRepository.InsertAsync(entity);
        }


         public async Task DeleteAsync(Guid bookId)
        {
            var entity = await _bookRepository.FindByIdAsync(bookId);
            if (entity == null)
                throw new UserFriendlyException(message: "数据字典不存在");
            await _bookRepository.DeleteAsync(entity);
        }
        public async Task<Book> UpdateAsync(Guid id, string name, BookType type, DateTime publishDate, float price)
        {
            var entity = await _bookRepository.FindByIdAsync(id);
            if (entity == null)
                throw new UserFriendlyException(message: "数据字典不存在");
            entity.Update(name, type, publishDate, price);
            return await _bookRepository.UpdateAsync(entity);
        }


    }
}
