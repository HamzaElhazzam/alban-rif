using System.ComponentModel.DataAnnotations;

namespace AlbanStore.Data;

public static class Roles
{
    public const string Owner = "Owner";
    public const string Manager = "Manager";
    public const string Customer = "Customer";

    public const string Staff = Owner + "," + Manager;
}

public class Category
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(100)] public string Slug { get; set; } = "";
    public int SortOrder { get; set; }
    public List<Product> Products { get; set; } = [];
}

public class Product
{
    public int Id { get; set; }
    [MaxLength(200)] public string Name { get; set; } = "";
    [MaxLength(2000)] public string? Description { get; set; }
    public decimal Price { get; set; }
    /// <summary>Old price shown crossed out (discount badge).</summary>
    public decimal? OldPrice { get; set; }
    [MaxLength(500)] public string? ImageUrl { get; set; }
    public bool InStock { get; set; } = true;
    public bool IsActive { get; set; } = true;
    /// <summary>Optional end date of the offer (shows a countdown on the product page).</summary>
    public DateTime? OfferEndsAt { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? DiscountPercent => OldPrice is > 0 && OldPrice > Price
        ? (int)Math.Round((1 - Price / OldPrice.Value) * 100)
        : null;
}

public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Delivered = 2,
    Cancelled = 3
}

public class Order
{
    public int Id { get; set; }
    /// <summary>The customer's account. Null for a guest order (placed without an account): no loyalty points.</summary>
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    /// <summary>Random secret so a guest can open their own confirmation page (order ids alone are guessable).</summary>
    [MaxLength(40)] public string PublicToken { get; set; } = Guid.NewGuid().ToString("N");

    [MaxLength(150)] public string CustomerName { get; set; } = "";
    [MaxLength(30)] public string Phone { get; set; } = "";
    [MaxLength(500)] public string Address { get; set; } = "";
    /// <summary>Egyptian governorate chosen by the customer; routes the order to that governorate's manager.</summary>
    [MaxLength(50)] public string Governorate { get; set; } = "";
    [MaxLength(1000)] public string? Notes { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal Total { get; set; }
    /// <summary>True once the loyalty point for this order has been granted (prevents double-granting).</summary>
    public bool PointAwarded { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ConfirmedAt { get; set; }
    public List<OrderItem> Items { get; set; } = [];
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ProductId { get; set; }
    [MaxLength(200)] public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public class PointTransaction
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    /// <summary>Positive = points added, negative = points removed.</summary>
    public int Delta { get; set; }
    [MaxLength(300)] public string Reason { get; set; } = "";
    public int? OrderId { get; set; }
    public string? CreatedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [MaxLength(200)] public string Title { get; set; } = "";
    [MaxLength(2000)] public string Message { get; set; } = "";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum TicketStatus
{
    Open = 0,
    Assigned = 1,
    Closed = 2
}

public class Ticket
{
    public int Id { get; set; }
    [MaxLength(200)] public string Subject { get; set; } = "";
    public string CustomerId { get; set; } = "";
    public ApplicationUser? Customer { get; set; }
    public string? AssignedToId { get; set; }
    public ApplicationUser? AssignedTo { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ClosedAt { get; set; }
    public List<TicketMessage> Messages { get; set; } = [];
}

public class TicketMessage
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }
    public string SenderId { get; set; } = "";
    public ApplicationUser? Sender { get; set; }
    [MaxLength(4000)] public string Content { get; set; } = "";
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
}

/// <summary>A governorate handled by a manager. A manager can have several; the owner assigns them.</summary>
public class ManagerGovernorate
{
    public string UserId { get; set; } = "";
    public ApplicationUser? User { get; set; }
    [MaxLength(50)] public string Governorate { get; set; } = "";
}

/// <summary>A slide of the home page banner. Owner and managers create, reorder, hide and delete them in the admin.</summary>
public class HeroSlide
{
    public int Id { get; set; }
    [MaxLength(200)] public string Title { get; set; } = "";
    [MaxLength(500)] public string? Subtitle { get; set; }
    [MaxLength(60)] public string? ButtonText { get; set; }
    /// <summary>Where the button goes: a site path ("/collections/special") or a full https:// address.</summary>
    [MaxLength(300)] public string? LinkUrl { get; set; }
    [MaxLength(500)] public string? ImageUrl { get; set; }
    /// <summary>True: the picture fills the whole slide behind the text. False: it is shown beside the text.</summary>
    public bool ImageAsBackground { get; set; }
    /// <summary>Colour preset when there is no background picture: green, gold, dark or blue.</summary>
    [MaxLength(20)] public string Theme { get; set; } = "green";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>Only site paths and http(s) links are accepted (never "javascript:").</summary>
    public static bool IsSafeLink(string? url) =>
        string.IsNullOrWhiteSpace(url)
        || (url.StartsWith('/') && !url.StartsWith("//") && !url.Contains('\\'))
        || Uri.TryCreate(url, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttps || u.Scheme == Uri.UriSchemeHttp);
}

public class Review
{
    public int Id { get; set; }
    [MaxLength(100)] public string AuthorName { get; set; } = "";
    [MaxLength(500)] public string Content { get; set; } = "";
    [MaxLength(50)] public string Source { get; set; } = "facebook";
    public bool IsVisible { get; set; } = true;
}
