using System;
using System.Collections.Generic;
using System.Linq;
namespace Probability_one
{
    class StatisticsAssignment
    {
        static void Main(string[] args)
        {
            double[] data = { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186, 177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

            Console.WriteLine("=== QUESTION 1: Statistical Measures ===\n");
            Console.WriteLine($"Data ({data.Length} values): {string.Join(", ", data)}\n");

           
            double mean = Mean(data);
            Console.WriteLine($"(i)   Mean               = {mean:F4}");

            
            var mode = Mode(data);
            Console.WriteLine($"(ii)  Mode               = {string.Join(", ", mode)}");

            double median = Percentile(data, 50);
            Console.WriteLine($"(iii) Median             = {median:F4}");

            
            double variance = Variance(data, mean);
            Console.WriteLine($"(iv)  Variance           = {variance:F4}");

           
            double p20 = Percentile(data, 20);
            Console.WriteLine($"(v)   P20                = {p20:F4}");

            
            double p50 = Percentile(data, 50);
            Console.WriteLine($"(vi)  P50                = {p50:F4}");

           
            double q3 = Percentile(data, 75);
            Console.WriteLine($"(vii) Third Quartile Q3  = {q3:F4}");

            
            double q2 = Percentile(data, 50);
            Console.WriteLine($"(viii)Second Quartile Q2 = {q2:F4}");

           
            Console.WriteLine($"(ix)  Third Quartile Q3  = {q3:F4}");

            
            double range = data.Max() - data.Min();
            Console.WriteLine($"(x)   Range              = {range:F4}");

            
            double q1 = Percentile(data, 25);
            double iqr = q3 - q1;
            Console.WriteLine($"(xi)  Interquartile Range (IQR) = {iqr:F4}  [Q1={q1:F4}, Q3={q3:F4}]");

            
            double stdDev = Math.Sqrt(variance);
            Console.WriteLine($"(xii) Standard Deviation = {stdDev:F4}");

            
            double sumOfDivisions = data.Sum(x => x / mean);
            Console.WriteLine($"(xiii)Summation of Divisions (Σ xi/mean) = {sumOfDivisions:F4}");

           
            Console.WriteLine("\n=== QUESTION 2: Outlier Detection ===\n");
            Console.WriteLine($"Method: IQR  |  Lower Fence = Q1 - 1.5*IQR = {q1 - 1.5 * iqr:F4}");
            Console.WriteLine($"              Upper Fence = Q3 + 1.5*IQR = {q3 + 1.5 * iqr:F4}\n");

            double lowerFence = q1 - 1.5 * iqr;
            double upperFence = q3 + 1.5 * iqr;

            Console.WriteLine($"{"Value",-10} {"Outlier?",-10}");
            Console.WriteLine(new string('-', 22));

            foreach (double val in data)
            {
                bool isOutlier = val < lowerFence || val > upperFence;
                Console.WriteLine($"{val,-10} {(isOutlier ? "YES ⚠️" : "No"),-10}");
            }

            var outliers = data.Where(x => x < lowerFence || x > upperFence).ToList();
            Console.WriteLine($"\nTotal Outliers Found: {outliers.Count}");
            if (outliers.Count > 0)
                Console.WriteLine($"Outlier Values: {string.Join(", ", outliers)}");
        }

        

        static double Mean(double[] data) => data.Average();

        static List<double> Mode(double[] data)
        {
            var freq = data.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
            int maxFreq = freq.Values.Max();
            return freq.Where(kv => kv.Value == maxFreq).Select(kv => kv.Key).OrderBy(x => x).ToList();
        }

        static double Variance(double[] data, double mean)
        {
           
            return data.Average(x => Math.Pow(x - mean, 2));
        }

  
        static double Percentile(double[] data, double percent)
        {
            double[] sorted = data.OrderBy(x => x).ToArray();
            int n = sorted.Length;
            double rank = (percent / 100.0) * (n - 1);
            int lower = (int)Math.Floor(rank);
            int upper = (int)Math.Ceiling(rank);
            if (lower == upper) return sorted[lower];
            return sorted[lower] + (rank - lower) * (sorted[upper] - sorted[lower]);
        }
    }
}
