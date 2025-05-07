using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnthonyKerbageProject
{
    public class FavoritesManager
    {
        private static string GetFilePath()
        {
            return $"favorites_{Session.CurrentOwnerId}.csv";
        }

        public static void AddFavorite(string propertyId)
        {
            var favorites = LoadFavorites();
            if (!favorites.Contains(propertyId))
            {
                File.AppendAllText(GetFilePath(), propertyId + Environment.NewLine);
            }
        }

        public static void RemoveFavorite(string propertyId)
        {
            var favorites = LoadFavorites();
            if (favorites.Contains(propertyId))
            {
                favorites.Remove(propertyId);
                File.WriteAllLines(GetFilePath(), favorites);
            }
        }

        public static List<string> LoadFavorites()
        {
            string path = GetFilePath();
            if (!File.Exists(path)) 
                return new List<string>();
            return File.ReadAllLines(path).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        }

        public static bool IsFavorite(string propertyId)
        {
            return LoadFavorites().Contains(propertyId);
        }
    }
}
