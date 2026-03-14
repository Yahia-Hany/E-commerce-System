using E_commerce_System.Entities;

namespace E_commerce_System
{
    public class Program
    {
        static void Main(string[] args)
        {
            var customer1 = new Customer
            {
                Name = "Yahia hany",
                Email = "yahiahhany_123@icloud.com"
            };
            var category1 = new Category
            {
                Name = "Electronics"
            };
            var product1 = new Product
            {
                Name = "Laptop",
                Price = 150,
                Category = category1
            };
            var order1 = new Order
            {
                Customer = customer1,
                OrderDate = DateTime.Now,
                OrderDetails = new List<OrderDetail>
                {
                    new OrderDetail
                    {
                        Product = product1,
                        Quantity = 2
                    }
                }
                
        };
            using var dbContext = new Data.ApplicationDbContext();
            //dbContext.Customers.Add(customer1);
            //dbContext.Categories.Add(category1);
            //dbContext.Products.Add(product1);
            //dbContext.Orders.Add(order1);


            //Customer? targetCustomer1 = dbContext.Customers.FirstOrDefault(e => e.Id == 1);
            //if (targetCustomer1 != null)
            //    dbContext.Remove(targetCustomer1);
            Product? targetProduct1 = dbContext.Products.FirstOrDefault(e => e.Id == 1);
            if (targetProduct1 != null)
                targetProduct1.Name = "I Phone 17 Pro Max";
            dbContext.SaveChanges();
        }
    }
}
