namespace BookStoreManagment.DataContext.Entities
{
    internal class Order : EntityBase   
    {
        public DateTime DateTime { get; set; } 
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public List<OrderDetail> OrderDetails { get; set; } = [];
    }
}
