using Kerbagio.Core.Data;
using Kerbagio.Core.Security;
using Kerbagio.Core.Services;

namespace Kerbagio.Core;

/// <summary>Creates and wires every service the app uses (composition root).</summary>
public sealed class KerbagioServices : IDisposable
{
    public KerbagioServices(Database db, AppPaths paths, PasswordHasher? hasher = null, TimeProvider? clock = null)
    {
        Database = db;
        Paths = paths;
        Session = new UserSession();

        Users = new UserRepository(db);
        Properties = new PropertyRepository(db);
        var sales = new SaleRepository(db);
        var inquiries = new InquiryRepository(db);
        var faces = new FaceTemplateRepository(db);

        Media = new MediaStore(paths);
        Auth = new AuthService(Users, hasher ?? new PasswordHasher(), Session, clock);
        Listings = new ListingService(Properties, sales, Media, Session, clock);
        Inquiries = new InquiryService(inquiries, Properties, Session);
        Reports = new ReportService(Listings, Session, paths, clock);
        Faces = new FaceService(faces, Session);
    }

    public Database Database { get; }
    public AppPaths Paths { get; }
    public UserSession Session { get; }
    public UserRepository Users { get; }
    public PropertyRepository Properties { get; }
    public MediaStore Media { get; }
    public AuthService Auth { get; }
    public ListingService Listings { get; }
    public InquiryService Inquiries { get; }
    public ReportService Reports { get; }
    public FaceService Faces { get; }

    public static KerbagioServices OpenDefault()
    {
        var paths = AppPaths.Default();
        return new KerbagioServices(Database.OpenFile(paths.DatabaseFile), paths);
    }

    public void Dispose() => Database.Dispose();
}
