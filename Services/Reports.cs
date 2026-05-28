using IceCreamSalesAnalyzer.Models;

namespace IceCreamSalesAnalyzer.Services
{
    public class Reports
    {
        public void Total(List<SaleRecord> list)
        {
            double total = 0;

            for (int i = 0; i < list.Count; i++)
            {
                total += list[i].TotalPrice;
            }

            Console.WriteLine("Total Sales");
            Console.WriteLine(total);
            Console.WriteLine();
        }

        public void MonthSales(List<SaleRecord> list)
        {
            Dictionary<string, double> map =
                new Dictionary<string, double>();

            for (int i = 0; i < list.Count; i++)
            {
                string month = list[i].Date.Substring(0, 7);

                if (!map.ContainsKey(month))
                {
                    map[month] = 0;
                }

                map[month] += list[i].TotalPrice;
            }

            Console.WriteLine("Month Wise Sales");

            foreach (var x in map)
            {
                Console.WriteLine(x.Key + " : " + x.Value);
            }

            Console.WriteLine();
        }

        public void Popular(List<SaleRecord> list)
        {
            Dictionary<string, Dictionary<string, List<int>>> data =
                new Dictionary<string, Dictionary<string, List<int>>>();

            for (int i = 0; i < list.Count; i++)
            {
                string month = list[i].Date.Substring(0, 7);

                if (!data.ContainsKey(month))
                {
                    data[month] =
                        new Dictionary<string, List<int>>();
                }

                if (!data[month].ContainsKey(list[i].SKU))
                {
                    data[month][list[i].SKU] =
                        new List<int>();
                }

                data[month][list[i].SKU].Add(list[i].Quantity);
            }

            Console.WriteLine("Popular Item");

            foreach (var m in data)
            {
                string item = "";
                int high = 0;

                foreach (var p in m.Value)
                {
                    int qty = 0;

                    for (int i = 0; i < p.Value.Count; i++)
                    {
                        qty += p.Value[i];
                    }

                    if (qty > high)
                    {
                        high = qty;
                        item = p.Key;
                    }
                }

                List<int> arr = m.Value[item];

                int min = arr[0];
                int max = arr[0];
                int sum = 0;

                for (int i = 0; i < arr.Count; i++)
                {
                    if (arr[i] < min)
                    {
                        min = arr[i];
                    }

                    if (arr[i] > max)
                    {
                        max = arr[i];
                    }

                    sum += arr[i];
                }

                double avg = (double)sum / arr.Count;

                Console.WriteLine(m.Key);
                Console.WriteLine("Item : " + item);
                Console.WriteLine("Min Orders : " + min);
                Console.WriteLine("Max Orders : " + max);
                Console.WriteLine("Avg Orders : " + avg);
                Console.WriteLine();
            }
        }

        public void Revenue(List<SaleRecord> list)
        {
            Dictionary<string, Dictionary<string, double>> data =
                new Dictionary<string, Dictionary<string, double>>();

            for (int i = 0; i < list.Count; i++)
            {
                string month = list[i].Date.Substring(0, 7);

                if (!data.ContainsKey(month))
                {
                    data[month] =
                        new Dictionary<string, double>();
                }

                if (!data[month].ContainsKey(list[i].SKU))
                {
                    data[month][list[i].SKU] = 0;
                }

                data[month][list[i].SKU] += list[i].TotalPrice;
            }

            Console.WriteLine("Highest Revenue Item");

            foreach (var m in data)
            {
                string item = "";
                double max = 0;

                foreach (var x in m.Value)
                {
                    if (x.Value > max)
                    {
                        max = x.Value;
                        item = x.Key;
                    }
                }

                Console.WriteLine(m.Key + " : " + item + " : " + max);
            }

            Console.WriteLine();
        }

        public void Growth(List<SaleRecord> list)
        {
            Dictionary<string, Dictionary<string, int>> data =
                new Dictionary<string, Dictionary<string, int>>();

            for (int i = 0; i < list.Count; i++)
            {
                string month = list[i].Date.Substring(0, 7);

                if (!data.ContainsKey(month))
                {
                    data[month] =
                        new Dictionary<string, int>();
                }

                if (!data[month].ContainsKey(list[i].SKU))
                {
                    data[month][list[i].SKU] = 0;
                }

                data[month][list[i].SKU] += list[i].Quantity;
            }

            string[] months = new string[data.Keys.Count];

            int k = 0;

            foreach (var x in data.Keys)
            {
                months[k] = x;
                k++;
            }

            Console.WriteLine("Month Growth");

            for (int i = 1; i < months.Length; i++)
            {
                string oldM = months[i - 1];
                string newM = months[i];

                Console.WriteLine(oldM + " -> " + newM);

                foreach (var item in data[newM])
                {
                    if (data[oldM].ContainsKey(item.Key))
                    {
                        int oldQty = data[oldM][item.Key];
                        int newQty = item.Value;

                        double per = 0;

                        if (oldQty != 0)
                        {
                            per =
                                ((double)(newQty - oldQty) / oldQty) * 100;
                        }

                        Console.WriteLine(item.Key + " : " + per + "%");
                    }
                }

                Console.WriteLine();
            }
        }
    }
}