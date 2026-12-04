using Kerbagio.Core.Data;
using Kerbagio.Core.Models;

namespace Kerbagio.Core.Services;

/// <summary>
/// "Contact owner". In v1 inquiries were appended to inquiries.csv and nobody could read them;
/// now they land in the listing owner's inbox.
/// </summary>
public sealed class InquiryService(InquiryRepository inquiries, PropertyRepository properties, UserSession session)
{
    public Result Send(long propertyId, string name, string email, string message)
    {
        var user = session.RequireUser();
        name = (name ?? "").Trim();
        email = (email ?? "").Trim();
        message = (message ?? "").Trim();

        var p = properties.GetById(propertyId);
        if (p is null || (p.Approval != ApprovalState.Approved && !user.IsAdmin))
        {
            return Result.Fail("This listing is no longer available.");
        }

        if (p.OwnerId == user.Id)
        {
            return Result.Fail("This is your own listing.");
        }

        if (name.Length is < 2 or > 80)
        {
            return Result.Fail("Enter your name (2–80 characters).", nameof(name));
        }

        if (!AuthService.IsValidEmail(email))
        {
            return Result.Fail("Enter a valid email address so the owner can reply.", nameof(email));
        }

        if (message.Length is < 10 or > 2000)
        {
            return Result.Fail("Write a message of 10–2000 characters.", nameof(message));
        }

        inquiries.Insert(new Inquiry
        {
            PropertyId = propertyId,
            SenderId = user.Id,
            Name = name,
            Email = email,
            Message = message,
        });
        return Result.Success();
    }

    /// <summary>Inquiries about my listings; administrators see all of them.</summary>
    public IReadOnlyList<Inquiry> Inbox()
    {
        var user = session.RequireUser();
        return inquiries.ListForOwner(user.IsAdmin ? null : user.Id);
    }

    public int UnreadCount()
    {
        var user = session.Current;
        return user is null ? 0 : inquiries.CountUnread(user.IsAdmin ? null : user.Id);
    }

    public void MarkRead(long id, bool read = true)
    {
        RequireOwnInquiry(id);
        inquiries.MarkRead(id, read);
    }

    public void Delete(long id)
    {
        RequireOwnInquiry(id);
        inquiries.Delete(id);
    }

    private void RequireOwnInquiry(long id)
    {
        var user = session.RequireUser();
        var q = inquiries.GetById(id) ?? throw new InvalidOperationException("Inquiry not found.");
        if (!user.IsAdmin && q.OwnerId != user.Id)
        {
            throw new PermissionDeniedException("This inquiry is about someone else's listing.");
        }
    }
}
