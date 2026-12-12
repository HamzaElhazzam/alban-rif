using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace AlbanStore.Services;

public class CartItem
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public int Quantity { get; set; } = 1;
}

/// <summary>
/// Shopping cart for the current browser tab, persisted in (encrypted) localStorage so it
/// survives page reloads. Anyone can fill the cart and place an order (members also earn points).
/// </summary>
public class CartService(ProtectedLocalStorage storage)
{
    private const string Key = "cart";
    private List<CartItem> items = [];
    private bool loaded;

    public event Action? Changed;

    public IReadOnlyList<CartItem> Items => items;
    public int Count => items.Sum(i => i.Quantity);
    public decimal Total => items.Sum(i => i.Price * i.Quantity);

    /// <summary>Must be called after the first render (JS interop is not available while prerendering).</summary>
    public async Task EnsureLoadedAsync()
    {
        if (loaded) return;
        try
        {
            var result = await storage.GetAsync<List<CartItem>>(Key);
            items = result.Success && result.Value is not null ? result.Value : [];
        }
        catch
        {
            items = [];
        }
        loaded = true;
        Changed?.Invoke();
    }

    public async Task AddAsync(int productId, string name, decimal price, string? imageUrl, int quantity = 1)
    {
        await EnsureLoadedAsync();
        var existing = items.FirstOrDefault(i => i.ProductId == productId);
        if (existing is null)
            items.Add(new CartItem { ProductId = productId, Name = name, Price = price, ImageUrl = imageUrl, Quantity = quantity });
        else
            existing.Quantity = Math.Min(99, existing.Quantity + quantity);
        await SaveAsync();
    }

    public async Task SetQuantityAsync(int productId, int quantity)
    {
        var item = items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null) return;
        if (quantity <= 0) items.Remove(item);
        else item.Quantity = Math.Min(99, quantity);
        await SaveAsync();
    }

    public async Task RemoveAsync(int productId) => await SetQuantityAsync(productId, 0);

    public async Task ClearAsync()
    {
        items = [];
        await SaveAsync();
    }

    private async Task SaveAsync()
    {
        try { await storage.SetAsync(Key, items); } catch { /* storage unavailable: keep in memory */ }
        Changed?.Invoke();
    }
}
