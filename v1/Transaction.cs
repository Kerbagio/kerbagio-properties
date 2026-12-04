using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnthonyKerbageProject
{
    public class Transaction
    {
        public string ?PropertyId { get; set; }
        public string ?BuyerName { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        public string ToCSV()
        {
            return $"{PropertyId},{BuyerName},{Amount},{Date:yyyy-MM-dd}";
        }

        public static Transaction FromCSV(string line)
        {
            var parts = line.Split(',');
            decimal.TryParse(parts[2], out decimal amount);
            DateTime.TryParse(parts[3], out DateTime date);

            return new Transaction
            {
                PropertyId = parts[0],
                BuyerName = parts[1],
                Amount = amount,
                Date = date
            };
        }
    }
}
