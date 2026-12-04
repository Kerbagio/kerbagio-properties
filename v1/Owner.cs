using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnthonyKerbageProject
{
    public class Owner
    {
        public string ?Id { get; set; }
        public string ?FullName { get; set; }
        public string ?Email { get; set; }

        public string ToCSV()
        {
            return $"{Id},{FullName},{Email}";
        }

        public static Owner FromCSV(string line)
        {
            var parts = line.Split(',');
            return new Owner
            {
                Id = parts[0],
                FullName = parts[1],
                Email = parts[2]
            };
        }
    }
}
