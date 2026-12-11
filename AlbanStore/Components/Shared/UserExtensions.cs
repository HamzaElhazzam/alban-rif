using System.Security.Claims;
using AlbanStore.Data;

namespace AlbanStore.Components.Shared;

public static class UserExtensions
{
    public static string? Id(this ClaimsPrincipal user) => user.FindFirstValue(ClaimTypes.NameIdentifier);
    public static bool IsOwner(this ClaimsPrincipal user) => user.IsInRole(Roles.Owner);
    public static bool IsStaff(this ClaimsPrincipal user) => user.IsInRole(Roles.Owner) || user.IsInRole(Roles.Manager);

    public static string Local(this DateTime utc) => utc.ToLocalTime().ToString("yyyy/MM/dd HH:mm");

    public static string Label(this OrderStatus s) => s switch
    {
        OrderStatus.Pending => "في الانتظار",
        OrderStatus.Confirmed => "مؤكد",
        OrderStatus.Delivered => "تم التوصيل",
        OrderStatus.Cancelled => "ملغي",
        _ => s.ToString()
    };

    public static string Badge(this OrderStatus s) => s switch
    {
        OrderStatus.Pending => "bg-warning text-dark",
        OrderStatus.Confirmed => "bg-success",
        OrderStatus.Delivered => "bg-primary",
        OrderStatus.Cancelled => "bg-secondary",
        _ => "bg-light"
    };

    public static string Label(this TicketStatus s) => s switch
    {
        TicketStatus.Open => "جديدة",
        TicketStatus.Assigned => "قيد المعالجة",
        TicketStatus.Closed => "مغلقة",
        _ => s.ToString()
    };

    public static string Badge(this TicketStatus s) => s switch
    {
        TicketStatus.Open => "bg-danger",
        TicketStatus.Assigned => "bg-info text-dark",
        TicketStatus.Closed => "bg-secondary",
        _ => "bg-light"
    };
}
