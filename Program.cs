Product product1 = new Product("apple", 1000,3);
Product product2 = new Product("banana", 10,5);
Product product3 = new Product("graps", 10,5);
Product product4 = new Product("bread", 10,5);
Product product5 = new Product("peas", 10,5);
List<Product> products = [];
products.Add(product1);
products.Add(product2);
products.Add(product3);
products.Add(product4);
products.Add(product5);
foreach (var item in products)
{
    System.Console.WriteLine($"{item.Name} - {item.Price} - in stock: {item.Quantity}");
}
product1.Sell(5);
product1.Sell(3);
product1.AddStock(2);

product2.AddReview("frech");
product2.AddReview(" and cheap");
foreach (var item in product2.Reviews)
{
    System.Console.Write(item);
}
System.Console.WriteLine();
System.Console.WriteLine(product1.GetPriceWithVat());

// task 2

List<Employee> employees = [];
