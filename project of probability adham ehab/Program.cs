using System;
using System.Collections.Generic;
using System.Linq;

namespace project_of_probability_adham_ehab
{
    // OOP Version using Inheritance,
    // Polymorphism, Encapsulation using System.Collections.Generic;
    // using System.Linq;
    class PercentileCalculator : Calculator
    {
        private double percentile;

        public PercentileCalculator(double p)
        {
            percentile = p;
        }

        public override void Calculate(StatisticsData data)
        {
            var nums = data.Numbers;
            int n = data.Count;

            double position = (percentile / 100) * (n + 1);

            if (position <= 1)
            {
                Console.WriteLine($"P{percentile} = {nums[0]}");
                return;
            }
            if (position >= n)
            {
                Console.WriteLine($"P{percentile} = {nums[n - 1]}");
                return;
            }

            int lowerIndex = (int)position - 1;
            double fraction = position - Math.Floor(position);

            double value = nums[lowerIndex] + fraction * (nums[lowerIndex + 1] - nums[lowerIndex]);

            Console.WriteLine($"P{percentile} = {value:F2}");
        }
    }
    class StatisticsData
    {
        private List<double> numbers;

        public StatisticsData(List<double> nums)
        {
            numbers = nums;
            numbers.Sort();
        }

        public List<double> Numbers => numbers;
        public int Count => numbers.Count;

    }

    abstract class Calculator
    {
        public abstract void Calculate(StatisticsData data);
    }


    class MeanCalculator : Calculator
    {
        public override void Calculate(StatisticsData data)
        {
            Console.WriteLine($"Mean = {data.Numbers.Average():F2}");
        } 
    }

    class MedianCalculator : Calculator
    {
        public override void Calculate(StatisticsData data) 
        {
            int n = data.Count;
            double median = (n % 2 == 1) ? data.Numbers[n / 2] : 
                (data.Numbers[n / 2 - 1] + data.Numbers[n / 2]) / 2;
            Console.WriteLine($"Median = {median:F2}");
        }
    }

    class ModeCalculator : Calculator
    { 
        public override void Calculate(StatisticsData data)
        { 
            double mode = data.Numbers.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key;
            Console.WriteLine($"Mode = {mode}");
        }
    }
    class QuartileCalculator : Calculator
    {
        private double GetMedian(List<double> list)
        {
            int n = list.Count;
            return (n % 2 == 1)
                ? list[n / 2]
                : (list[n / 2 - 1] + list[n / 2]) / 2;
        }

        public override void Calculate(StatisticsData data)
        {
            var nums = data.Numbers;
            int n = data.Count;

            double q2 = GetMedian(nums);

            var lowerHalf = nums.Take(n / 2).ToList();
            var upperHalf = nums.Skip((n + 1) / 2).ToList();

            double q1 = GetMedian(lowerHalf);
            double q3 = GetMedian(upperHalf);

            Console.WriteLine($"Q1 = {q1:F2}");
            Console.WriteLine($"Q2 (Median) = {q2:F2}");
            Console.WriteLine($"Q3 = {q3:F2}");
        }
    }
    class RangeCalculator : Calculator
    {
        public override void Calculate(StatisticsData data)
        {
            double range = data.Numbers.Max() - data.Numbers.Min();
            Console.WriteLine($"Range = {range}");
        }
    }
    class IQRCalculator : Calculator
    {
        private double GetMedian(List<double> list)
        {
            int n = list.Count;
            return (n % 2 == 1)
                ? list[n / 2]
                : (list[n / 2 - 1] + list[n / 2]) / 2;
        }

        public override void Calculate(StatisticsData data)
        {
            var nums = data.Numbers;
            int n = data.Count;

            var lowerHalf = nums.Take(n / 2).ToList();
            var upperHalf = nums.Skip((n + 1) / 2).ToList();

            double q1 = GetMedian(lowerHalf);
            double q3 = GetMedian(upperHalf);

            double iqr = q3 - q1;

            Console.WriteLine($"IQR = {iqr:F2}");
        }
    }
    class StandardDeviationCalculator : Calculator
    {
        public override void Calculate(StatisticsData data)
        {
            var nums = data.Numbers;
            double mean = nums.Average();

            double sum = nums.Sum(x => Math.Pow(x - mean, 2));

            double variance = sum / nums.Count; // population

            double stdDev = Math.Sqrt(variance);

            Console.WriteLine($"Standard Deviation = {stdDev:F2}");
        }
    }
    class SummationCalculator : Calculator
    {
        public override void Calculate(StatisticsData data)
        {
            double sum = data.Numbers.Sum();
            Console.WriteLine($"Summation (Σx) = {sum}");
        }
    }

    class OutlierCalculator : Calculator
    {
        public override void Calculate(StatisticsData data)
        {
            double q1 = data.Numbers[data.Count / 4]; 
            double q3 = data.Numbers[(3 * data.Count) / 4];
            double iqr = q3 - q1;
            double lower = q1 - 1.5 * iqr;
            double upper = q3 + 1.5 * iqr;

            Console.WriteLine("Outliers:");
            foreach (double x in data.Numbers)
            {
                if (x < lower || x > upper)
                    Console.WriteLine(x);
            }
        }

    }

    class Program
    {
        static void Main()
        {
            List<double> nums = new List<double> 
            { 115, 182, 191, 31, 196, 1099, 5, 172, 10, 179, 83, 21, 20, 21, 186,
                177, 195, 193, 188, 199, 62, 109, 105, 183, 110 };

            StatisticsData data = new StatisticsData(nums);

            List<Calculator> calculators = new List<Calculator>
            {
            new MeanCalculator(),
            new MedianCalculator(),
            new ModeCalculator(),
            new OutlierCalculator(),
            new PercentileCalculator(20),
            new PercentileCalculator(50),

            new QuartileCalculator(),
            new RangeCalculator(),
            new IQRCalculator(),
            new StandardDeviationCalculator(),
            new SummationCalculator()

            };

            foreach (Calculator calc in calculators)
            {
                calc.Calculate(data);
                Console.WriteLine();
            }
        }

    }
  
}
