namespace Assignment_11._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        static int MaximizeProfit(int[] prices)
        {
            int maximumProfit = 0;

            for (int dayOfPurchase = 0; dayOfPurchase < prices.Length; dayOfPurchase++)
            {
                for (int dayOfSale = dayOfPurchase + 1; dayOfSale < prices.Length; dayOfSale++)
                {
                    int profit = prices[dayOfSale] - prices[dayOfPurchase];
                    maximumProfit = profit > maximumProfit ? profit : maximumProfit;
                }
            }

            return maximumProfit;
        }
    }
}
