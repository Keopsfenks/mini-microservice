// Re-export shared cart service for cart-zone
export * from './shared-cart';

// Adapt shared service to async API for React Query compatibility
import { sharedCartService, Cart, AddToCartRequest } from './shared-cart';

class AsyncCartService {
  // Get current user's cart
  async getCart(): Promise<Cart> {
    // Mock delay to simulate API call
    await new Promise(resolve => setTimeout(resolve, 100));
    return sharedCartService.getCart();
  }

  // Add item to cart
  async addToCart(item: AddToCartRequest): Promise<Cart> {
    await new Promise(resolve => setTimeout(resolve, 100));
    return sharedCartService.addToCart(item);
  }

  // Update item quantity
  async updateCartItem(itemId: string, quantity: number): Promise<Cart> {
    await new Promise(resolve => setTimeout(resolve, 100));
    return sharedCartService.updateCartItem(itemId, quantity);
  }

  // Remove item from cart
  async removeCartItem(itemId: string): Promise<Cart> {
    await new Promise(resolve => setTimeout(resolve, 100));
    return sharedCartService.removeCartItem(itemId);
  }

  // Clear cart
  async clearCart(): Promise<void> {
    await new Promise(resolve => setTimeout(resolve, 100));
    sharedCartService.clearCart();
  }

  // Get cart item count
  async getCartItemCount(): Promise<number> {
    try {
      const cart = await this.getCart();
      return cart.totalItems;
    } catch {
      return 0;
    }
  }

  // Listen for cart updates (for real-time sync)
  onCartUpdate(callback: (cart: Cart) => void): () => void {
    return sharedCartService.onCartUpdate(callback);
  }
}

export const cartService = new AsyncCartService();
