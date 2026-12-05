using System.Security.Cryptography;
using Kerbagio.Core;
using Kerbagio.Core.Models;

namespace Kerbagio.App;

/// <summary>
/// Optional demo data offered on first launch, so every screen has something in it: published
/// listings and a sale by the administrator, plus a sample member ("Karim Saab") with a listing
/// waiting for approval and two messages in the administrator's inbox. The member gets a random
/// password nobody knows, so the account can't be used to sign in.
/// </summary>
public static class SampleData
{
    public static void Seed(KerbagioServices services)
    {
        ArgumentNullException.ThrowIfNull(services);
        var listings = services.Listings;
        var year = DateTime.Today.Year;

        PropertyDraft[] drafts =
        [
            new("Sea-view apartment", "Jounieh, Keserwan",
                "Bright third-floor apartment with an open view of the bay, a covered parking spot and 24/7 generator.",
                285_000m, 165, 3, 2, 2016, ListingStatus.Available),
            new("Modern loft near Hamra", "Hamra, Beirut",
                "Renovated one-bedroom loft a short walk from the universities, cafés and the Corniche.",
                210_000m, 95, 1, 1, 2019, ListingStatus.New),
            new("Family villa with garden", "Broummana, Metn",
                "Five-bedroom villa on two floors with a 600 m² garden, a fireplace and mountain views.",
                720_000m, 380, 5, 4, 2008, ListingStatus.Available),
            new("Stone house in the old town", "Byblos",
                "Traditional sandstone house with arched windows and high ceilings, restored in 2020.",
                455_000m, 210, 3, 2, 1962, ListingStatus.PriceReduced),
            new("Penthouse with terrace", "Achrafieh, Beirut",
                "Top-floor penthouse with a 120 m² terrace, three parking spots and a private elevator.",
                980_000m, 290, 4, 4, 2021, ListingStatus.Available),
            new("Chalet close to the slopes", "Faraya, Keserwan",
                "Cozy two-bedroom chalet a five-minute drive from the ski resort. Sold furnished.",
                160_000m, 85, 2, 1, 2012, ListingStatus.Available),
            new("Beach house project", "Batroun, North",
                "New four-bedroom beach houses under construction, delivery planned next year.",
                540_000m, 230, 4, 3, year + 1, ListingStatus.ComingSoon),
            new("Garden apartment", "Zahle, Bekaa",
                "Ground-floor apartment with a private garden in a quiet residential street.",
                135_000m, 140, 3, 2, 2010, ListingStatus.Available),
        ];

        var ids = new List<long>();
        foreach (var d in drafts)
        {
            var r = listings.Create(d, [], []);
            if (r.Ok)
            {
                ids.Add(r.Value);
            }
        }

        if (ids.Count > 0)
        {
            listings.MarkSold(ids[^1], "Nadia Khoury", 128_000m, DateTime.Today.AddDays(-12));
        }

        AddSampleMember(services, ids);
    }

    private static void AddSampleMember(KerbagioServices services, List<long> adminListings)
    {
        var admin = services.Session.RequireUser();
        var password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(18)) + "a1";
        var member = services.Auth.Register("karim.saab", "karim@example.com", password, "Karim Saab");
        if (!member.Ok)
        {
            return;
        }

        try
        {
            services.Auth.SignIn("karim.saab", password);
            services.Listings.Create(new PropertyDraft("Duplex with mountain view", "Aley, Mount Lebanon",
                "Two-level duplex with a large balcony facing the mountains and a private parking spot.",
                310_000m, 200, 4, 3, 2015, ListingStatus.New), [], []);

            if (adminListings.Count >= 3)
            {
                services.Inquiries.Send(adminListings[0], "Karim Saab", "karim@example.com",
                    "Hello, is the sea-view apartment still available? Could I visit it this Saturday morning?");
                services.Inquiries.Send(adminListings[2], "Karim Saab", "karim@example.com",
                    "Hi, I'm interested in the villa in Broummana. Is the price negotiable, and is the garden shared with anyone?");
            }
        }
        finally
        {
            services.Auth.SignInVerified(admin.Id); // back to the administrator who asked for the samples
        }
    }
}
