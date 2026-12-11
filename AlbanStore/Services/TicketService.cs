using AlbanStore.Data;
using Microsoft.EntityFrameworkCore;

namespace AlbanStore.Services;

public record ChatMessage(int Id, string SenderId, string SenderName, bool FromStaff, string Content, DateTime SentAt);

public class TicketService(
    IDbContextFactory<ApplicationDbContext> dbFactory,
    LiveEvents live,
    NotificationService notifications)
{
    public async Task<Ticket> CreateAsync(string customerId, string subject, string firstMessage)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var ticket = new Ticket { CustomerId = customerId, Subject = subject.Trim() };
        ticket.Messages.Add(new TicketMessage { SenderId = customerId, Content = firstMessage.Trim() });
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();
        await live.RaiseTicketChanged(ticket.Id);
        return ticket;
    }

    /// <summary>Owner assigns a ticket to a manager (or to themself).</summary>
    public async Task AssignAsync(int ticketId, string staffUserId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var ticket = await db.Tickets.FirstAsync(t => t.Id == ticketId);
        var staff = await db.Users.FirstAsync(u => u.Id == staffUserId);
        ticket.AssignedToId = staffUserId;
        if (ticket.Status != TicketStatus.Closed) ticket.Status = TicketStatus.Assigned;
        await db.SaveChangesAsync();

        await notifications.SendAsync(staffUserId, "🎫 تذكرة جديدة مسندة إليك",
            $"تم إسناد التذكرة #{ticket.Id} \"{ticket.Subject}\" إليك.");
        await notifications.SendAsync(ticket.CustomerId, "💬 تم استلام تذكرتك",
            $"المسؤول {staff.FullName} سيتابع معك التذكرة #{ticket.Id} الآن.");
        await live.RaiseTicketChanged(ticket.Id);
    }

    public async Task CloseAsync(int ticketId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var ticket = await db.Tickets.FirstAsync(t => t.Id == ticketId);
        ticket.Status = TicketStatus.Closed;
        ticket.ClosedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await live.RaiseTicketChanged(ticket.Id);
    }

    public async Task ReopenAsync(int ticketId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var ticket = await db.Tickets.FirstAsync(t => t.Id == ticketId);
        ticket.Status = ticket.AssignedToId is null ? TicketStatus.Open : TicketStatus.Assigned;
        ticket.ClosedAt = null;
        await db.SaveChangesAsync();
        await live.RaiseTicketChanged(ticket.Id);
    }

    /// <summary>
    /// Who may read and write in a ticket: its customer, the manager it is assigned to, and the owner.
    /// </summary>
    public static bool CanAccess(Ticket t, string userId, bool isOwner) =>
        isOwner || t.CustomerId == userId || t.AssignedToId == userId;

    public async Task<Ticket?> GetAsync(int ticketId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Tickets.AsNoTracking()
            .Include(t => t.Customer)
            .Include(t => t.AssignedTo)
            .FirstOrDefaultAsync(t => t.Id == ticketId);
    }

    public async Task<List<ChatMessage>> GetMessagesAsync(int ticketId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var customerId = await db.Tickets.Where(t => t.Id == ticketId).Select(t => t.CustomerId).FirstAsync();
        return await db.TicketMessages.AsNoTracking()
            .Where(m => m.TicketId == ticketId)
            .OrderBy(m => m.SentAt)
            .Select(m => new ChatMessage(m.Id, m.SenderId, m.Sender!.FullName, m.SenderId != customerId, m.Content, m.SentAt))
            .ToListAsync();
    }

    public async Task SendMessageAsync(int ticketId, string senderId, bool senderIsOwner, string content)
    {
        content = content.Trim();
        if (content.Length == 0) return;

        await using var db = await dbFactory.CreateDbContextAsync();
        var ticket = await db.Tickets.FirstAsync(t => t.Id == ticketId);
        if (!CanAccess(ticket, senderId, senderIsOwner))
            throw new UnauthorizedAccessException();
        if (ticket.Status == TicketStatus.Closed)
            throw new InvalidOperationException("التذكرة مغلقة");

        db.TicketMessages.Add(new TicketMessage { TicketId = ticketId, SenderId = senderId, Content = content });
        await db.SaveChangesAsync();
        await live.RaiseTicketMessageAdded(ticketId);
    }
}
