namespace Assignment_11._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int[]> testCases =
            [
                [ 7, 1, 5, 3, 6, 4 ],
                [ 7, 6, 4, 3, 1 ],
                [ 1, 2, 3, 4, 5 ],
                [ 3, 2, 5, 1, 6, 0, 3 ],
                [ 1 ],
                []
            ];

            foreach (var testCase in testCases)
            {
                Console.WriteLine($"Maximum profit: {MaximizeProfit(testCase)}");
            }
        }

        //static int MaximizeProfit(int[] prices)
        //{
        //    int maximumProfit = 0;

        //    for (int dayOfPurchase = 0; dayOfPurchase < prices.Length; dayOfPurchase++)
        //    {
        //        for (int dayOfSale = dayOfPurchase + 1; dayOfSale < prices.Length; dayOfSale++)
        //        {
        //            int profit = prices[dayOfSale] - prices[dayOfPurchase];
        //            maximumProfit = profit > maximumProfit ? profit : maximumProfit;
        //        }
        //    }

        //    return maximumProfit;
        //}

        static int MaximizeProfit(int[] prices)
        {
            int maximumProfit = 0;
            int days = prices.Length;

            if (days > 1)
            {
                int purchasePrice = prices[0];
                int currentPrice;
                int profit;

                for(int day = 1; day < days; day++)
                {
                    currentPrice = prices[day];
                    if(purchasePrice > currentPrice)
                    {
                        purchasePrice = currentPrice;
                    }
                    else
                    {
                        profit = currentPrice - purchasePrice;
                        maximumProfit = profit > maximumProfit ? profit : maximumProfit;
                    }
                }
            }

            return maximumProfit;
        }
    }
}
