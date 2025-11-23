using netcore_blazor_e_commerce.Models;

namespace netcore_blazor_e_commerce.Services;

public class CartService
{
    private readonly List<CartItem> _cartItems = new();
    private readonly ProductService _productService;

    public event Action? OnChange;

    public CartService(ProductService productService)
    {
        _productService = productService;
    }

    public async Task AddToCartAsync(int productId, int quantity = 1)
    {
        var product = await _productService.GetProductByIdAsync(productId);
        if (product == null || !product.IsAvailable)
            return;

        var existingItem = _cartItems.FirstOrDefault(item => item.ProductId == productId);
        
        if (existingItem != null)
        {
            existingItem.Quantity += quantity;
        }
        else
        {
            _cartItems.Add(new CartItem
            {
                ProductId = productId,
                Product = product,
                Quantity = quantity
            });
        }

        NotifyStateChanged();
    }

    public Task RemoveFromCartAsync(int productId)
    {
        var item = _cartItems.FirstOrDefault(item => item.ProductId == productId);
        if (item != null)
        {
            _cartItems.Remove(item);
            NotifyStateChanged();
        }

        return Task.CompletedTask;
    }

    public Task UpdateQuantityAsync(int productId, int quantity)
    {
        var item = _cartItems.FirstOrDefault(item => item.ProductId == productId);
        if (item != null)
        {
            if (quantity <= 0)
            {
                _cartItems.Remove(item);
            }
            else
            {
                item.Quantity = quantity;
            }
            NotifyStateChanged();
        }

        return Task.CompletedTask;
    }

    public Task<List<CartItem>> GetCartItemsAsync()
    {
        return Task.FromResult(_cartItems.ToList());
    }

    public Task<int> GetCartItemCountAsync()
    {
        return Task.FromResult(_cartItems.Sum(item => item.Quantity));
    }

    public Task<decimal> GetCartTotalAsync()
    {
        return Task.FromResult(_cartItems.Sum(item => item.Subtotal));
    }

    public Task ClearCartAsync()
    {
        _cartItems.Clear();
        NotifyStateChanged();
        return Task.CompletedTask;
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
