import { Product, VariantDto } from './catalog';

interface CartItem {
  id: string;
  productId: string;
  variantId?: string;
  quantity: number;
  price: number;
  product: Product;
  variant?: VariantDto;
}

interface AddToCartPayload {
  productId: string;
  variantId?: string;
  quantity: number;
  price: number;
}

// Cart integration service for home-zone
export class CartIntegration {
  private static readonly CART_ZONE_URL = process.env.NODE_ENV === 'production' 
    ? 'https://cart-zone.kayra-export.com' 
    : 'http://localhost:3001';

  static async addToCart(product: Product, variant?: VariantDto, quantity: number = 1): Promise<void> {
    try {
      // Calculate the price based on variant or base price
      const price = variant ? variant.salePrice : product.basePrice;
      
      const payload: AddToCartPayload = {
        productId: product.id,
        variantId: variant?.id,
        quantity,
        price
      };

      // Try to communicate with cart-zone via API
      const response = await fetch(`${CartIntegration.CART_ZONE_URL}/api/cart/add`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(payload),
        credentials: 'include', // For cookie-based sessions
      });

      if (!response.ok) {
        throw new Error('Failed to add item to cart');
      }

      // Show success notification
      this.showNotification('Product added to cart successfully!', 'success');
      
      // Optionally trigger a custom event for cart count update
      window.dispatchEvent(new CustomEvent('cartUpdated', { detail: { action: 'add', productId: product.id } }));
      
    } catch (error) {
      console.error('Failed to add to cart:', error);
      
      // Fallback: try localStorage-based cart for cross-app communication
      this.addToLocalStorageCart(product, variant, quantity);
      this.showNotification('Product added to cart!', 'success');
    }
  }

  private static addToLocalStorageCart(product: Product, variant?: VariantDto, quantity: number = 1): void {
    try {
      const cartKey = 'kayra-cart';
      const existingCart = JSON.parse(localStorage.getItem(cartKey) || '[]') as CartItem[];
      
      const price = variant ? variant.salePrice : product.basePrice;
      const cartItemId = variant ? `${product.id}-${variant.id}` : product.id;
      
      // Check if item already exists
      const existingItemIndex = existingCart.findIndex(item => 
        item.productId === product.id && item.variantId === variant?.id
      );
      
      if (existingItemIndex >= 0) {
        // Update quantity
        existingCart[existingItemIndex].quantity += quantity;
      } else {
        // Add new item
        const newItem: CartItem = {
          id: cartItemId,
          productId: product.id,
          variantId: variant?.id,
          quantity,
          price,
          product,
          variant
        };
        existingCart.push(newItem);
      }
      
      localStorage.setItem(cartKey, JSON.stringify(existingCart));
      
      // Trigger storage event for cross-tab communication
      window.dispatchEvent(new StorageEvent('storage', {
        key: cartKey,
        newValue: JSON.stringify(existingCart),
        storageArea: localStorage
      }));
      
    } catch (error) {
      console.error('Failed to add to localStorage cart:', error);
    }
  }

  private static showNotification(message: string, type: 'success' | 'error' = 'success'): void {
    // Simple notification implementation
    const notification = document.createElement('div');
    notification.className = `fixed top-4 right-4 z-50 px-4 py-2 rounded-md text-white transition-opacity duration-300 ${
      type === 'success' ? 'bg-green-500' : 'bg-red-500'
    }`;
    notification.textContent = message;
    
    document.body.appendChild(notification);
    
    // Auto remove after 3 seconds
    setTimeout(() => {
      notification.style.opacity = '0';
      setTimeout(() => {
        document.body.removeChild(notification);
      }, 300);
    }, 3000);
  }

  static openCartZone(): void {
    // Open cart-zone in a new tab
    window.open(CartIntegration.CART_ZONE_URL, '_blank');
  }
}
