using BookStoreManagment.DataContext.Entities;


namespace BookStoreManagment.BookDb.entities
{
    internal class Author : EntityBase
    {
        
        public string Name { get; set; } = null!;
        public List<AuthorBook> AuthorBooks { get; set; } = [];
        

    }
}
