using AlbanStore.Data;
using Microsoft.EntityFrameworkCore;

namespace AlbanStore.Services;

public class PointsService(
    IDbContextFactory<ApplicationDbContext> dbFactory,
    LiveEvents live,
    NotificationService notifications,
    StoreSettings settings)
{
    /// <summary>Adds (or removes, when negative) points and records the reason in the history.</summary>
    public async Task<int> AdjustAsync(string userId, int delta, string reason, string? staffId, int? orderId = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new InvalidOperationException("المستخدم غير موجود");

        var before = user.Points;
        user.Points = Math.Max(0, user.Points + delta);
        db.PointTransactions.Add(new PointTransaction
        {
            UserId = userId,
            Delta = user.Points - before,
            Reason = reason,
            OrderId = orderId,
            CreatedById = staffId
        });
        await db.SaveChangesAsync();
        await live.RaisePointsChanged(userId);

        // Let the customer know when they reach the reward threshold.
        if (before < settings.RewardThreshold && user.Points >= settings.RewardThreshold)
        {
            await notifications.SendAsync(userId, "🎉 وصلت إلى " + settings.RewardThreshold + " نقاط!",
                "مبروك! لقد جمعت " + user.Points + " نقطة. سيتواصل معك فريقنا قريباً بخصوص هديتك.");
        }
        return user.Points;
    }

    /// <summary>Sets an exact balance (owner correction).</summary>
    public async Task SetAsync(string userId, int newBalance, string reason, string staffId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var current = await db.Users.Where(u => u.Id == userId).Select(u => u.Points).FirstAsync();
        await AdjustAsync(userId, Math.Max(0, newBalance) - current, reason, staffId);
    }

    public async Task<List<PointTransaction>> HistoryAsync(string userId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        return await db.PointTransactions.AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    /// <summary>
    /// Sends the custom reward notification and (optionally) deducts the threshold points
    /// so the customer starts collecting again.
    /// </summary>
    public async Task SendRewardAsync(string userId, string title, string message, bool redeemPoints, string staffId)
    {
        await notifications.SendAsync(userId, title, message);
        if (redeemPoints)
        {
            await AdjustAsync(userId, -settings.RewardThreshold, "استبدال النقاط بهدية", staffId);
        }
    }
}
