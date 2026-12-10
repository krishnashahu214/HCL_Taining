ShoppingCart .Net Training

using System;
using System.Collections.Generic;

public class Product
{
    public int ProductId;
    public string ProductName;
    public double Price;
    public int AvailableStock;
}

public class CartItem : Product
{
    public int Quantity;
    public double TotalPrice;

    public void CalcTotPrice()
    {
        TotalPrice = Quantity * Price;
    }
}

public class ShoppingCart
{
    public static void Main(string[] args)
    {
        List<Product> products = new List<Product>();
        int pid = 102;
        Product p1 = new Product
        {
            ProductId = 101,
            ProductName = "Laptop",
            Price = 50000,
            AvailableStock = 10
        };

        products.Add(p1);

        List<CartItem> myCart = new List<CartItem>();

        CartItem item = new CartItem
        {
            ProductId = 101,
            ProductName = "Laptop",
            Price = 50000,
            AvailableStock = 10,
            Quantity = 2
        };
        myCart.Add(item);
        int cid = 102;

        item.CalcTotPrice();

        Console.WriteLine("Product: " + item.ProductName);
        Console.WriteLine("Quantity: " + item.Quantity);
        Console.WriteLine("Total Price: " + item.TotalPrice);



        int choice;
        do
        {
            Console.WriteLine("\n====== MAIN MENU ======");
            Console.WriteLine("1. Display Available Products");
            Console.WriteLine("2. Add Product to Cart ");
            Console.WriteLine("3. View Shopping Cart ");
            Console.WriteLine("4. Update Product Quantity ");
            Console.WriteLine("5. Remove Product from Cart ");
            Console.WriteLine("6. Search Product ");
            Console.WriteLine("7. Generate Final Bill ");
            Console.WriteLine("8. Exit");

            Console.Write("Enter Choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("ID  Product Price Stock");
                    foreach (var i in products) {
                        Console.WriteLine(i.ProductId + " " + i.ProductName + " " + i.Price + " " + i.AvailableStock);
                    }
                    break;

                case 2: 
                    Product pr = new Product();
                    pr.ProductId = pid++;
                    Console.WriteLine("Name of the product : ");
                    pr.ProductName = Console.ReadLine();
                    Console.WriteLine("Price of the product : ");
                    pr.Price = double.Parse(Console.ReadLine());
                    Console.WriteLine("Available stock of the product : ");
                    pr.AvailableStock = int.Parse(Console.ReadLine());
                    products.Add(pr);
                    break;

                case 3: 
                    Console.WriteLine("========== MY SHOPPING CART ========== ");
                    Console.WriteLine("ID  Product Price Quantity Total");
                    foreach (var i in myCart) {
                        i.CalcTotPrice();
                        Console.WriteLine(i.ProductId + " " + i.ProductName + " " + i.Price + " " + i.Quantity + " " + i.TotalPrice);
                    }
                    break;

                case 4:
                    Console.WriteLine("Enter Product id :");
                    int prodid = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter New Quantity :");
                    int quant = int.Parse(Console.ReadLine());
                    foreach (var i in myCart) {
                        if (i.ProductId == prodid) {
                            i.Quantity = quant;
                            break;
                        }
                        else {
                            Console.WriteLine("Product not found");
                        }
                    }
                    
                    break;

                case 5:
                    Console.WriteLine("Enter Product id :");
                    int produid = int.Parse(Console.ReadLine());
                    foreach (var i in myCart) {
                        if (i.ProductId == produid) {
                            products.Remove(i);
                            break;
                        }
                        else {
                            Console.WriteLine("Product not found");
                        }
                    }
                    
                    break;
                
                    
                
            }

        } while (choice != 8);
    }
}