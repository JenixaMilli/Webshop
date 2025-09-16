using System.Diagnostics;
using Webshop.ProductData;

namespace Webshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> inventory = new List<Product>()
            {
                new Book {Name = "PotatoTech", Brand = " Potatis united ", Price = 99.99, Author = "Robin Kano", },
                new Clothing {Name = "Polo by poole", Brand = "Temu", Price = 59.99, Size = "L"},
                new Electronic { Name = "Iphone", Brand = "Apple", Price = 9999.99, WarrantyYears = 3},
            };

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Tamims Webshop ===");
                Console.WriteLine("[1]. Lägg till Produkter");
                Console.WriteLine("[2]. Lista Produkter");
                Console.WriteLine("[3]. Antal produkter");
                Console.WriteLine("[4]. Total värde");
                Console.WriteLine("[5]. Ändra golbal rabatt");
                Console.WriteLine("[6]. AAvslta");

                int choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddProductMenu(inventory);
                        break;
                    case 2:
                        ListProducts(inventory);
                        break;
                    case 3:
                        Console.WriteLine(Product.TotalCount);
                        break;
                    case 4:
                        Console.WriteLine($"The total value of your inventory is {CalculateTotalValue(inventory)}");
                        break;
                    case 5:
                        Console.WriteLine("5");
                        break;
                    case 6:
                        Console.WriteLine("6");
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;


                }
            }

            static void AddProductMenu(List<Product> inventory)
            {
                Console.WriteLine("[1]. Book");
                Console.WriteLine("[2]. Electronic");
                Console.WriteLine("[3]. Cloting");

                int coice = int.Parse(Console.ReadLine());
                switch (coice)
                {
                    case 1:
                        Book b = new Book();
                        FillCommonFields(b);
                        Console.WriteLine("Author: ");
                        b.Author = Console.ReadLine();
                        inventory.Add(b);
                        break;
                    case 2:
                        Electronic e = new Electronic();
                        FillCommonFields(e);
                        Console.WriteLine("Warranty (year): ");
                        e.WarrantyYears = int.Parse(Console.ReadLine());
                        inventory.Add(e);
                        break;
                    case 3:
                        Clothing c = new Clothing();
                        FillCommonFields(c);
                        Console.WriteLine("Size: ");
                        c.Size = Console.ReadLine();
                        inventory.Add(c);
                        break;
                    default:
                        break;

                }

            }

            static void FillCommonFields(Product p)
            {
                Console.WriteLine("Name: ");
                p.Name = Console.ReadLine();
                Console.WriteLine("Brand: ");
                p.Brand = Console.ReadLine();
                Console.WriteLine("Price: ");
                p.Price = double.Parse(Console.ReadLine());
            }

            static void ListProducts(List<Product> products)
            {
                foreach (Product p in products)
                {
                    Console.WriteLine(p.ProductInformation);
                }
            }

            static double CalculateTotalValue(List<Product> products)
            {
                double sum = 0;
                foreach (Product p in products)
                {
                    sum += p.Price;
                }
                return sum;
            }


            static void (ChangeGlobalDiscount()

            {
                Console.WriteLine("New discount in %: ");
                double percent = double.Parse(Console.ReadLine());
                Product.SetGlobbalDiscountPercent(percent);
            }
        }

    }
}
