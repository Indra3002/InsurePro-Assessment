using IceCreamSalesAnalyzer.Models;
using IceCreamSalesAnalyzer.Services;

namespace IceCreamSalesAnalyzer
{
    class Program
    {
        static void Main(string[] args)
        {
            string data = @"Date,SKU,Unit Price,Quantity,Total Price
2019-01-01,Death by Chocolate,180,5,900
2019-01-01,Cake Fudge,150,1,150
2019-01-01,Cake Fudge,150,1,150
2019-01-01,Cake Fudge,150,3,450
2019-01-01,Death by Chocolate,180,1,180
2019-01-01,Vanilla Double Scoop,80,3,240
2019-01-01,Butterscotch Single Scoop,60,5,300
2019-01-01,Vanilla Single Scoop,50,5,250
2019-01-01,Cake Fudge,150,5,750
2019-01-01,Hot Chocolate Fudge,120,3,360
2019-01-01,Butterscotch Single Scoop,60,5,300
2019-01-01,Chocolate Europa Double Scoop,100,1,100
2019-01-01,Hot Chocolate Fudge,120,2,240
2019-01-01,Caramel Crunch Single Scoop,70,4,280
2019-01-01,Hot Chocolate Fudge,120,2,240
2019-01-01,Hot Chocolate Fudge,120,4,480
2019-01-01,Hot Chocolate Fudge,120,2,240
2019-01-01,Cafe Caramel,160,5,800
2019-01-01,Vanilla Double Scoop,80,4,320
2019-01-01,Butterscotch Single Scoop,60,3,180
2019-02-01,Butterscotch Single Scoop,60,3,180
2019-02-01,Vanilla Single Scoop,50,2,100
2019-02-01,Butterscotch Single Scoop,60,3,180
2019-02-01,Vanilla Double Scoop,80,1,80
2019-02-01,Death by Chocolate,180,2,360
2019-02-01,Cafe Caramel,160,2,320
2019-02-01,Pista Single Scoop,60,3,180
2019-02-01,Hot Chocolate Fudge,120,2,240
2019-02-01,Vanilla Single Scoop,50,3,150
2019-02-01,Vanilla Single Scoop,50,5,250
2019-02-01,Cake Fudge,150,1,150
2019-02-01,Vanilla Single Scoop,50,4,200
2019-02-01,Vanilla Double Scoop,80,3,240
2019-02-01,Cake Fudge,150,1,150
2019-02-01,Vanilla Double Scoop,80,5,400
2019-02-01,Hot Chocolate Fudge,120,5,600
2019-02-01,Vanilla Double Scoop,80,2,160
2019-02-01,Vanilla Double Scoop,80,3,240
2019-02-01,Hot Chocolate Fudge,120,5,600
2019-02-01,Cake Fudge,150,5,750
2019-03-01,Vanilla Single Scoop,50,5,250
2019-03-01,Cake Fudge,150,5,750
2019-03-01,Pista Single Scoop,60,1,60
2019-03-01,Butterscotch Single Scoop,60,2,120
2019-03-01,Vanilla Double Scoop,80,1,80
2019-03-01,Cafe Caramel,160,1,160
2019-03-01,Cake Fudge,150,5,750
2019-03-01,Trilogy,160,5,800
2019-03-01,Butterscotch Single Scoop,60,3,180
2019-03-01,Death by Chocolate,180,2,360
2019-03-01,Butterscotch Single Scoop,60,1,60
2019-03-01,Hot Chocolate Fudge,120,3,360
2019-03-01,Cake Fudge,150,2,300
2019-03-01,Cake Fudge,150,2,300
2019-03-01,Vanilla Single Scoop,50,4,100
2019-03-01,Cafe Caramel,160,0,160
2019-03-01,Cake Fudge,150,5,750
2019-03-01,Cafe Caramel,160,5,800
2019-03-01,Almond Fudge,150,1,150
2019-03-01,Cake Fudge,150,1,150`";

            DataReader dr = new DataReader();

            List<SaleRecord> list = dr.GetData(data);

            CheckData cd = new CheckData();

            List<string> errs = cd.Verify(list);

            Console.WriteLine("Errors");

            for (int i = 0; i < errs.Count; i++)
            {
                Console.WriteLine(errs[i]);
            }

            Console.WriteLine();

            Reports rp = new Reports();

            rp.Total(list);

            rp.MonthSales(list);

            rp.Popular(list);

            rp.Revenue(list);

            rp.Growth(list);
        }
    }
}

/*
1) What was the most complex part of the assignment for you personally and why?
The part I found a bit tricky was doing all the calculations without LINQ. 
Since we couldn’t use built-in grouping functions, 
I had to manually handle grouping using dictionaries and multiple loops, 
especially for month-wise and item-wise aggregation. 
It took some thinking to keep the logic clean.

2) Describe a bug you expect to hit while implementing this and how you would debug it.
One bug I was expecting was divide by zero during the growth percentage calculation, 
especially when the previous month value is zero or missing. 
To handle or debug it, I would print intermediate dictionary values and check month-wise data before doing the calculation to make sure the inputs are valid.

3) Does your solution handle larger data sets without any performance implications?
Yes, the solution should work for larger datasets because most of the operations are 
based on dictionary lookups and single-pass loops. 
So the time complexity is mostly linear, which keeps it reasonably efficient even when data grows.
*/