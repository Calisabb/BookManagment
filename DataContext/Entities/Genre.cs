namespace BookStoreManagment.DataContext.Entities
{
    internal class Genre : EntityBase
    {
        
        public string Name { get; set; } = null!;

        public List<Book> Books { get; set; } = [];

    }
}
