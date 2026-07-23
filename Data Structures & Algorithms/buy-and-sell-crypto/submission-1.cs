public class Solution {
    public int MaxProfit(int[] prices) {
        int minimumPrice = prices[0];
        int maximumProfit = 0;
        int profit = 0;
        for (int i = 1; i < prices.Length; i++)
        {
            if (prices[i] < minimumPrice)
                minimumPrice = prices[i];
            profit = prices[i] - minimumPrice;
            if (profit > maximumProfit)
                maximumProfit = profit;
        }

        return maximumProfit;
    }
}
