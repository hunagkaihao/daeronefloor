using AutoMapper;
using Lion.AbpPro.BookManagement.Books;
using Lion.AbpPro.BookManagement.Books.Dto;

namespace Lion.AbpPro.BookManagement;

public class BookManagementApplicationAutoMapperProfile : Profile
{
    public BookManagementApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */
        CreateMap<CreateBookDto, Book>(MemberList.None); ;
        CreateMap<Book, CreateBookDto>();
        CreateMap<UpdateBookDto, Book>(MemberList.None); ;
        CreateMap<Book, UpdateBookDto>();
        CreateMap<Book, BookDto>();
    }
}
