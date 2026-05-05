using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Cart;
using ECommerce.Domain.Catalog;

namespace ECommerce.Application.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _uow;
        public CartService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<CartDto?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        {
            var cartRepo = _uow.Repository<Cart>();
            var carts = await cartRepo.ListAsync(c => ((Cart)c).UserId == userId);
            var cart = carts.FirstOrDefault();
            if (cart == null) return null;
            var itemRepo = _uow.Repository<CartItem>();
            var items = cart.Items.Select(i => new CartItemDto
            {
                Id = i.Id,
                ProductVariantId = i.ProductVariantId,
                Quantity = i.Quantity,
                SKU = i.ProductVariant?.SKU ?? string.Empty,
                ProductName = i.ProductVariant?.Product?.Name ?? string.Empty
            }).ToList();
            return new CartDto { Id = cart.Id, UserId = cart.UserId, Items = items };
        }

        public async Task AddItemAsync(Guid userId, AddCartItemDto dto, CancellationToken ct = default)
        {
            var cartRepo = _uow.Repository<Cart>();
            var carts = await cartRepo.ListAsync(c => ((Cart)c).UserId == userId);
            var cart = carts.FirstOrDefault();
            if (cart == null)
            {
                cart = new Cart { UserId = userId };
                await cartRepo.AddAsync(cart);
            }
            var item = new CartItem { CartId = cart.Id, ProductVariantId = dto.ProductVariantId, Quantity = dto.Quantity };
            var itemRepo = _uow.Repository<CartItem>();
            await itemRepo.AddAsync(item);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task RemoveItemAsync(Guid userId, Guid cartItemId, CancellationToken ct = default)
        {
            var itemRepo = _uow.Repository<CartItem>();
            var items = await itemRepo.ListAsync(i => ((CartItem)i).Id == cartItemId && ((CartItem)i).Cart!.UserId == userId);
            var item = items.FirstOrDefault();
            if (item == null) return;
            itemRepo.Remove(item);
            await _uow.SaveChangesAsync(ct);
        }
    }
}