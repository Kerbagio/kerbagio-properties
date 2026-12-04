using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;
using System.Threading.Tasks;


namespace AnthonyKerbageProject
{
    public static class ReportGenerator
    {
       
        public static string GenerateCsvReport()
        {
            const string PropertyFile = "properties.csv";
            const string TransactionFile = "transactions.csv";
            const string ReportFolder = "Reports";

            if (!Directory.Exists(ReportFolder))
                Directory.CreateDirectory(ReportFolder);

            var reportLines = new List<string>
            {
        "Real Estate Report",
        $"Generated on,{DateTime.Now}",
        ""
            };


            reportLines.Add("Section,Status,Count");

            var statusCounts = new Dictionary<string, int>();

            if (File.Exists(PropertyFile))
            {
                foreach (var line in File.ReadAllLines(PropertyFile))
                {
                    var parts = line.Split(',');

                    
                    if (parts.Length >= 8)
                    {
                        string status = parts[7].Trim();

                        if (!statusCounts.ContainsKey(status))
                            statusCounts[status] = 0;

                        statusCounts[status]++;
                    }
                }

                foreach (var kvp in statusCounts)
                {
                    reportLines.Add($"Availability Summary,{kvp.Key},{kvp.Value}");
                }
            }
            else
            {
                reportLines.Add("Availability Summary,No property data found,0");
            }

            reportLines.Add("");
            reportLines.Add("Section,ID,Location,Size,Price,Beds,Baths,Year Built,OwnerId,Status,");

            if (File.Exists(PropertyFile))
            {
                foreach (var line in File.ReadAllLines(PropertyFile))
                {
                    var parts = line.Split(',');

                    if (parts.Length >= 10)
                    {
                        string id = parts[0];
                        string location = parts[1];
                        string price = parts[2];
                        string size = parts[3];
                        string beds = parts[4];
                        string baths = parts[5];
                        
                        string status = parts[7];
                        string year = parts[8];
                        string ownerId = parts[9];

                        reportLines.Add($"Property,{id},{location},{price},{size},{beds},{baths},{year},{ownerId},{status}");
                    }
                }
            }
            reportLines.Add("");
            reportLines.Add("Section,Buyer,Price,Date");

            if (File.Exists(TransactionFile))
            {
                foreach (var line in File.ReadAllLines(TransactionFile))
                {
                    var parts = line.Split(',');
                    if (parts.Length < 3) continue;
                    string id = parts[0];
                    string buyer = parts[1];
                    
                    string price = parts[2];
                    string date = parts[3];

                    reportLines.Add($"Transaction,{id},{buyer},{price},{date}");
                }
            }



            string filePath = Path.Combine(ReportFolder, $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
            File.WriteAllLines(filePath, reportLines, Encoding.UTF8);
            return filePath;
        }


        



    }


}
