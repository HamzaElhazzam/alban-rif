using AlbanStore.Data;
using Microsoft.EntityFrameworkCore;

namespace AlbanStore.Services;

public class NotificationService(IDbContextFactory<ApplicationDbContext> dbFactory, LiveEvents live)
{
    public async Task SendAsync(string userId, string title, string message)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        db.Notifications.Add(new Notification { UserId = userId, Title = title, Message = message });
        await db.SaveChangesAsync();
        await live.RaiseNotificationCreated(userId);
    }

    public async Task<List<Notification>> GetForUserAsync(string userId, int take = 50)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Notifications.AsNoTracking()
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(take)
            .ToListAsync();
    }

    public async Task<int> UnreadCountAsync(string userId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task MarkAllReadAsync(string userId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        await db.Notifications.Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
        await live.RaiseNotificationCreated(userId);
    }
}
