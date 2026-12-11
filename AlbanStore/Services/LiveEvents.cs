namespace AlbanStore.Services;

/// <summary>
/// In-process real-time event broker. Blazor Server keeps one SignalR connection (circuit)
/// per open browser tab; components subscribe here and re-render through that connection,
/// so every change (new chat message, new notification, new order...) appears instantly
/// on every open screen without refreshing.
/// </summary>
public class LiveEvents
{
    /// <summary>A notification was created for the given user id.</summary>
    public event Func<string, Task>? NotificationCreated;

    /// <summary>A chat message was added to the given ticket id.</summary>
    public event Func<int, Task>? TicketMessageAdded;

    /// <summary>A ticket was created, assigned or closed.</summary>
    public event Func<int, Task>? TicketChanged;

    /// <summary>An order was placed or its status changed.</summary>
    public event Func<int, Task>? OrderChanged;

    /// <summary>A user's points balance changed.</summary>
    public event Func<string, Task>? PointsChanged;

    public Task RaiseNotificationCreated(string userId) => Raise(NotificationCreated, userId);
    public Task RaiseTicketMessageAdded(int ticketId) => Raise(TicketMessageAdded, ticketId);
    public Task RaiseTicketChanged(int ticketId) => Raise(TicketChanged, ticketId);
    public Task RaiseOrderChanged(int orderId) => Raise(OrderChanged, orderId);
    public Task RaisePointsChanged(string userId) => Raise(PointsChanged, userId);

    private static async Task Raise<T>(Func<T, Task>? handler, T arg)
    {
        if (handler is null) return;
        foreach (var h in handler.GetInvocationList().Cast<Func<T, Task>>())
        {
            try { await h(arg); }
            catch { /* one closed tab must not break the others */ }
        }
    }
}
