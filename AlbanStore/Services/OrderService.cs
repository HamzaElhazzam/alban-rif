using AlbanStore.Data;
using Microsoft.EntityFrameworkCore;

namespace AlbanStore.Services;

public record CheckoutForm(string CustomerName, string Phone, string Governorate, string Address, string? Notes);

public class OrderService(
    IDbContextFactory<ApplicationDbContext> dbFactory,
    LiveEvents live,
    PointsService points,
    NotificationService notifications,
    StoreSettings settings)
{
    /// <summary>Places an order. <paramref name="userId"/> is null for a guest (no account, so no loyalty points).</summary>
    public async Task<Order> PlaceOrderAsync(string? userId, CheckoutForm form, IReadOnlyList<CartItem> cart)
    {
        if (cart.Count == 0) throw new InvalidOperationException("السلة فارغة");
        if (!Governorates.IsValid(form.Governorate)) throw new InvalidOperationException("يرجى اختيار المحافظة");

        await using var db = await dbFactory.CreateDbContextAsync();

        // Always take prices from the database, never trust the browser.
        var ids = cart.Select(c => c.ProductId).ToList();
        var products = await db.Products.Where(p => ids.Contains(p.Id) && p.IsActive).ToDictionaryAsync(p => p.Id);

        var order = new Order
        {
            UserId = userId,
            CustomerName = form.CustomerName.Trim(),
            Phone = form.Phone.Trim(),
            Governorate = form.Governorate,
            Address = form.Address.Trim(),
            Notes = string.IsNullOrWhiteSpace(form.Notes) ? null : form.Notes.Trim()
        };

        foreach (var item in cart)
        {
            if (!products.TryGetValue(item.ProductId, out var p))
                throw new InvalidOperationException("منتج غير متوفر: " + item.Name);
            if (!p.InStock)
                throw new InvalidOperationException("نفذ المخزون: " + p.Name);

            order.Items.Add(new OrderItem
            {
                ProductId = p.Id,
                ProductName = p.Name,
                UnitPrice = p.Price,
                Quantity = Math.Clamp(item.Quantity, 1, 99)
            });
        }
        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        db.Orders.Add(order);

        // Members: remember the latest address/phone on the profile to pre-fill the next order.
        if (userId is not null)
        {
            var user = await db.Users.FirstAsync(u => u.Id == userId);
            user.Address = order.Address;
            user.PhoneNumber ??= order.Phone;
        }

        await db.SaveChangesAsync();
        await live.RaiseOrderChanged(order.Id);
        return order;
    }

    /// <summary>Owner: any order. Manager: only orders of the governorates assigned to them.</summary>
    private static async Task EnsureCanHandleAsync(ApplicationDbContext db, Order order, string staffId)
    {
        if (await db.IsOwnerAsync(staffId)) return;
        var governorates = await db.ManagedGovernoratesAsync(staffId);
        if (!governorates.Contains(order.Governorate))
            throw new UnauthorizedAccessException("هذا الطلب ليس ضمن محافظاتك.");
    }

    /// <summary>Staff confirms the order after calling the customer: grants the loyalty point.</summary>
    public async Task ConfirmAsync(int orderId, string staffId)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var order = await db.Orders.FirstAsync(o => o.Id == orderId);
        await EnsureCanHandleAsync(db, order, staffId);
        if (order.Status != OrderStatus.Pending) return;

        order.Status = OrderStatus.Confirmed;
        order.ConfirmedAt = DateTime.UtcNow;
        // Guests have no account, so they earn no points.
        var award = !order.PointAwarded && order.UserId is not null;
        if (award) order.PointAwarded = true;
        await db.SaveChangesAsync();

        if (award && order.UserId is not null && settings.PointsPerOrder > 0)
        {
            var balance = await points.AdjustAsync(order.UserId, settings.PointsPerOrder,
                $"تأكيد الطلب رقم #{order.Id}", staffId, order.Id);
            await notifications.SendAsync(order.UserId, "✅ تم تأكيد طلبك",
                $"تم تأكيد طلبك رقم #{order.Id} وأضفنا لك {settings.PointsPerOrder} نقطة. رصيدك الآن {balance} نقطة.");
        }
        await live.RaiseOrderChanged(order.Id);
    }

    public async Task SetStatusAsync(int orderId, OrderStatus status, string staffId)
    {
        if (status == OrderStatus.Confirmed) { await ConfirmAsync(orderId, staffId); return; }

        await using var db = await dbFactory.CreateDbContextAsync();
        var order = await db.Orders.FirstAsync(o => o.Id == orderId);
        await EnsureCanHandleAsync(db, order, staffId);
        var previous = order.Status;
        order.Status = status;
        await db.SaveChangesAsync();

        if (status == OrderStatus.Cancelled && previous != OrderStatus.Cancelled)
        {
            // A cancelled order loses the point it earned.
            if (order.PointAwarded && order.UserId is not null)
            {
                order.PointAwarded = false;
                await db.SaveChangesAsync();
                await points.AdjustAsync(order.UserId, -settings.PointsPerOrder, $"إلغاء الطلب رقم #{order.Id}", staffId, order.Id);
            }
            if (order.UserId is not null)
                await notifications.SendAsync(order.UserId, "تم إلغاء الطلب", $"تم إلغاء طلبك رقم #{order.Id}. للاستفسار تواصل معنا عبر التذاكر.");
        }
        else if (status == OrderStatus.Delivered && order.UserId is not null)
        {
            await notifications.SendAsync(order.UserId, "🚚 تم توصيل طلبك", $"تم توصيل طلبك رقم #{order.Id}. بالهناء والشفاء!");
        }
        await live.RaiseOrderChanged(order.Id);
    }
}
