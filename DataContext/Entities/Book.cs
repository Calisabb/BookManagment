namespace BookStoreManagment.DataContext.Entities
{
    internal class Book : EntityBase
    {      
        public string Name { get; set; } = null!;
        public int GenreId { get; set; }
        public Genre? Genre { get; set; }
        public List<AuthorBook> AuthorBooks { get; set; } = [];
    }
}
