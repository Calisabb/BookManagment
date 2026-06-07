namespace BookStoreManagment.DataContext.Entities
{
    internal class Customer : EntityBase
    {
        public string Name { get; set; } = null!;
        public List<Order> Orders { get; set; } = [];
    }
}
