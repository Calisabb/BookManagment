using BookStoreManagment.BookDb.entities;

namespace BookStoreManagment.DataContext.Entities
{
    internal class AuthorBook : EntityBase
    {
        public int AuthorId { get; set; }
        public Author? Author { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        
    }
}
