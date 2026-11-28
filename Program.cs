namespace assignament_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //question 1
            double[] prices = new double[3] { 25.5, 40.0, 33.75 };
            Console.WriteLine($"second price : {prices[1]}");
            //question 2
            int[,] shelfCopies = new int[2, 2] {
                { 3, 5 },
                { 1, 4 }
            };
            Console.WriteLine(shelfCopies[1, 0]);
            //question 3
            Program mymethod = new Program();
            mymethod.PrintWelcomeMessage();
            //question 4
            PrintBookTitle("CleanCode");
            //question 5
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);
            // i will see 400 because the method AddBonusPages does not change the value of pages, it just returns a new value which is not stored or printed. To see the updated value, you would need to assign the result of AddBonusPages to a variable or print it directly.
            //question 6
            ApplyDiscount(prices);
            Console.WriteLine(prices[0]);
            // i will see 20.5 because the method ApplyDiscount modifies the first element of the prices array directly, reducing it by 5.0
            //question 7
            AddBonusPages2(ref pages);
            Console.WriteLine(pages);
            // i will see 450 because the method AddBonusPages2 uses the ref keyword, which allows it to modify the original pages variable directly, adding 50 to its value.
            //question 8
            ReplaceArray(ref prices);
            Console.WriteLine(prices.Length);
            //question 9
            string title = "Crhdfhdf";
            double price;
            if (TryGetPrice(title, out price))
            {
                Console.WriteLine($"The price of '{title}' is {price}");
            }
            else
            {
                Console.WriteLine($"Price for '{title}' not found.");
            }
            //question 10
            PrintBookInfo("Clean Code");
            PrintBookInfo("The Pragmatic Programmer", 352);



        }
        public void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        public static void PrintBookTitle(string Title)
        {
            Console.WriteLine($"Book Title: {Title}");
        }
        public static int AddBonusPages(int pages)
        {
            return pages + 50;
        }
        public static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5.0;
        }
        public static void AddBonusPages2(ref int pages)
        {
            pages += 50;
           
        }
        public static void ReplaceArray(ref double[] prices)
        {
            prices = new double[3] { 10.0, 12.5, 15.0 };
        }
        public static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;        

               
            }
            else
            {
            
                price = 0.0;
                return false;
            }
        }
        public static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Title: {title}, Pages: {pages}");
        }
    }
}
