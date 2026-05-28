using IceCreamSalesAnalyzer.Models;

namespace IceCreamSalesAnalyzer.Services
{
    public class CheckData
    {
        public List<string> Verify(List<SaleRecord> list)
        {
            List<string> errs = new List<string>();

            for (int i = 0; i < list.Count; i++)
            {
                SaleRecord s = list[i];

                if ((s.UnitPrice * s.Quantity) != s.TotalPrice)
                {
                    errs.Add("Row " + (i + 1) + " total mismatch");
                }

                if (s.Quantity < 1)
                {
                    errs.Add("Row " + (i + 1) + " quantity issue");
                }

                if (s.UnitPrice < 0)
                {
                    errs.Add("Row " + (i + 1) + " unit price issue");
                }

                if (s.TotalPrice < 0)
                {
                    errs.Add("Row " + (i + 1) + " total price issue");
                }

                DateTime dt;

                bool ok = DateTime.TryParse(s.Date, out dt);

                if (!ok)
                {
                    errs.Add("Row " + (i + 1) + " invalid date");
                }
            }

            return errs;
        }
    }
}