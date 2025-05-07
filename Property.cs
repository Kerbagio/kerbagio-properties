using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnthonyKerbageProject
{
    public enum ListingStatus
    {
        ComingSoon,
        New,
        PriceReduced,
        Available,
        Sold
    }
    public class Property
    {
        public string? Id { get; set; }
        public string? Location { get; set; }
        public decimal Price { get; set; }
        public double SizeInSquareMeters { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public List<string> ImagePaths { get; set; } = new List<string>();
        public ListingStatus Status { get; set; }
        public int YearBuilt { get; set; }
        public string ?OwnerId { get; set; }
        public List<string> DocumentPaths { get; set; } = new List<string>();

        public string ToCSV()
        {
            string imagesJoined = "\"" + string.Join(";", ImagePaths) + "\"";
            string docsJoined = string.Join(";", DocumentPaths);
            return $"{Id},{Location},{Price},{SizeInSquareMeters},{Bedrooms},{Bathrooms},{imagesJoined},{Status},{YearBuilt},{OwnerId},{docsJoined}";
        }

        public static Property FromCSV(string line)
        {
            var data = line.Split(',');

            decimal.TryParse(data[2], out decimal price);
            double.TryParse(data[3], out double size);
            int.TryParse(data[4], out int bedrooms);
            int.TryParse(data[5], out int bathrooms);
            Enum.TryParse(data[7], out ListingStatus status);
            int.TryParse(data[8], out int yearBuilt);

            var imagePaths = data[6].Split(';').ToList();

            return new Property
            {
                Id = data[0],
                Location = data[1],
                Price = price,
                SizeInSquareMeters = size,
                Bedrooms = bedrooms,
                Bathrooms = bathrooms,
                ImagePaths = data[6].Trim('"').Split(';').Where(File.Exists).ToList(),
                Status = status,
                YearBuilt = yearBuilt,
                OwnerId = data.Length > 9 ? data[9] : "UNKNOWN",
                DocumentPaths = data.Length > 10 ? data[10].Split(';', StringSplitOptions.RemoveEmptyEntries).Where(File.Exists).ToList() : new List<string>()
            };
        }
    }
}
