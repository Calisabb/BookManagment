namespace BookStoreManagment.DataContext.Entities
{
    internal class OrderDetail: EntityBase
    {
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int BookId { get; set; }
        public Book? Book { get; set; }
        public int Quantity { get; set; }
    }
}
