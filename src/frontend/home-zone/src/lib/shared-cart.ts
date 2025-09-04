// Shared cart utilities for multi-zone architecture
// Uses cookies for cross-domain sharing

export interface CartItem {
  id: string;
  productId: string;
  productName: string;
  price: number;
  quantity: number;
  image?: string;
  category?: string;
  brand?: string;
}

export interface Cart {
  id: string;
  items: CartItem[];
  totalItems: number;
  totalPrice: number;
  updatedAt: string;
}

export interface AddToCartRequest {
  productId: string;
  productName: string;
  price: number;
  quantity?: number;
  image?: string;
  category?: string;
  brand?: string;
}

// Cookie-based cart service for multi-zone
class SharedCartService {
  private cartCookieName = 'kayra_cart_data';
  private maxCookieSize = 4000; // 4KB limit for cookies

  // Get cart from cookie
  getCart(): Cart {
    if (typeof window === 'undefined') {
      return this.getEmptyCart();
    }

    try {
      const cartCookie = this.getCookie(this.cartCookieName);
      
      if (!cartCookie) {
        return this.getEmptyCart();
      }
      
      const decodedCart = decodeURIComponent(cartCookie);
      const parsedCart = JSON.parse(decodedCart);
      return parsedCart;
    } catch {
      // Silent error handling for production
      return this.getEmptyCart();
    }
  }

  // Save cart to cookie
  saveCart(cart: Cart): void {
    if (typeof window === 'undefined') return;
    
    try {
      const cartJson = JSON.stringify(cart);
      const encodedCart = encodeURIComponent(cartJson);
      
      if (encodedCart.length > this.maxCookieSize) {
        // Use localStorage fallback for large cart data
        localStorage.setItem('kayra_cart_fallback', cartJson);
        this.setCookie(this.cartCookieName, 'fallback', 7);
      } else {
        this.setCookie(this.cartCookieName, encodedCart, 7);
      }
      
      // Dispatch custom event for cross-zone updates
      window.dispatchEvent(new CustomEvent('cartUpdate', { 
        detail: cart 
      }));
      
    } catch {
      // Silent error handling for production
    }
  }

  // Add item to cart
  addToCart(item: AddToCartRequest): Cart {
    const cart = this.getCart();
    
    // Check if item already exists
    const existingItemIndex = cart.items.findIndex(
      cartItem => cartItem.productId === item.productId
    );

    if (existingItemIndex >= 0) {
      // Update quantity
      cart.items[existingItemIndex].quantity += item.quantity || 1;
    } else {
      // Add new item
      const newItem: CartItem = {
        id: `item-${Date.now()}-${Math.random()}`,
        productId: item.productId,
        productName: item.productName,
        price: item.price,
        quantity: item.quantity || 1,
        image: item.image,
        category: item.category,
        brand: item.brand
      };
      cart.items.push(newItem);
    }

    // Recalculate totals
    cart.totalItems = cart.items.reduce((sum, item) => sum + item.quantity, 0);
    cart.totalPrice = cart.items.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    cart.updatedAt = new Date().toISOString();

    this.saveCart(cart);
    return cart;
  }

  // Update item quantity
  updateCartItem(itemId: string, quantity: number): Cart {
    const cart = this.getCart();
    const itemIndex = cart.items.findIndex(item => item.id === itemId);
    
    if (itemIndex >= 0) {
      if (quantity <= 0) {
        // Remove item if quantity is 0 or less
        cart.items.splice(itemIndex, 1);
      } else {
        cart.items[itemIndex].quantity = quantity;
      }
      
      // Recalculate totals
      cart.totalItems = cart.items.reduce((sum, item) => sum + item.quantity, 0);
      cart.totalPrice = cart.items.reduce((sum, item) => sum + (item.price * item.quantity), 0);
      cart.updatedAt = new Date().toISOString();
      
      this.saveCart(cart);
    }
    
    return cart;
  }

  // Remove item from cart
  removeCartItem(itemId: string): Cart {
    const cart = this.getCart();
    cart.items = cart.items.filter(item => item.id !== itemId);
    
    // Recalculate totals
    cart.totalItems = cart.items.reduce((sum, item) => sum + item.quantity, 0);
    cart.totalPrice = cart.items.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    cart.updatedAt = new Date().toISOString();
    
    this.saveCart(cart);
    return cart;
  }

  // Clear cart
  clearCart(): Cart {
    const emptyCart = this.getEmptyCart();
    this.saveCart(emptyCart);
    return emptyCart;
  }

  // Get cart item count
  getCartItemCount(): number {
    const cart = this.getCart();
    return cart.totalItems;
  }

  // Listen for cart updates
  onCartUpdate(callback: (cart: Cart) => void): () => void {
    if (typeof window === 'undefined') {
      return () => {};
    }

    const handleCartUpdate = (event: CustomEvent) => {
      callback(event.detail);
    };

    window.addEventListener('cartUpdate', handleCartUpdate as EventListener);
    
    return () => {
      window.removeEventListener('cartUpdate', handleCartUpdate as EventListener);
    };
  }

  // Cookie utilities
  private setCookie(name: string, value: string, days: number): void {
    const expires = new Date();
    expires.setTime(expires.getTime() + days * 24 * 60 * 60 * 1000);
    document.cookie = `${name}=${value};expires=${expires.toUTCString()};path=/;SameSite=Lax`;
  }

  private getCookie(name: string): string | null {
    const nameEQ = name + "=";
    const ca = document.cookie.split(';');
    for (let i = 0; i < ca.length; i++) {
      let c = ca[i];
      while (c.charAt(0) === ' ') c = c.substring(1, c.length);
      if (c.indexOf(nameEQ) === 0) return c.substring(nameEQ.length, c.length);
    }
    return null;
  }

  private getEmptyCart(): Cart {
    return {
      id: `cart-${Date.now()}`,
      items: [],
      totalItems: 0,
      totalPrice: 0,
      updatedAt: new Date().toISOString()
    };
  }
}

export const sharedCartService = new SharedCartService();
