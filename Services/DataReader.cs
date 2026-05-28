using IceCreamSalesAnalyzer.Models;

namespace IceCreamSalesAnalyzer.Services
{
    public class DataReader
    {
        public List<SaleRecord> GetData(string data)
        {
            List<SaleRecord> list = new List<SaleRecord>();

            string[] rows = data.Split('\n');

            for (int i = 1; i < rows.Length; i++)
            {
                string row = rows[i].Trim();

                if (row == "")
                {
                    continue;
                }

                string[] cols = row.Split(',');

                if (cols.Length < 5)
                {
                    continue;
                }

                SaleRecord s = new SaleRecord();

                s.Date = cols[0].Trim();
                s.SKU = cols[1].Trim();

                double up = 0;
                int qty = 0;
                double tp = 0;

                double.TryParse(cols[2].Trim(), out up);
                int.TryParse(cols[3].Trim(), out qty);
                double.TryParse(cols[4].Trim(), out tp);

                s.UnitPrice = up;
                s.Quantity = qty;
                s.TotalPrice = tp;

                list.Add(s);
            }

            return list;
        }
    }
}