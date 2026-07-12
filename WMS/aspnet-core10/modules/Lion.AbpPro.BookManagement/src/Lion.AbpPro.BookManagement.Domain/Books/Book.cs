using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Domain.Entities.Auditing;

namespace Lion.AbpPro.BookManagement.Books
{
    public class Book : AuditedAggregateRoot<Guid>
    {
        public string Name { get; set; }

        public BookType Type { get; set; }

        public DateTime PublishDate { get; set; }

        public float Price { get; set; }

        public Book()
        { }
        public Book(Guid id, string name, BookType type, DateTime publishDate, float price)
        { 
            Id = id;
            Name = name; 
            Type = type; 
            PublishDate = publishDate;    
            Price = price; 
        }

        public void Update(string name, BookType type, DateTime publishDate, float price)
        {
            Name = name;
            Type = type;
            PublishDate = publishDate;
            Price = price;
        }
    }
}
