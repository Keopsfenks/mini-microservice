'use client';

import { useState, useEffect } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { cartService, Cart } from '@/lib/cart';
import { CartHeader } from '@/components/CartHeader';
import { CartItemComponent } from '@/components/CartItemComponent';
import { CartSummary } from '@/components/CartSummary';
import { ShoppingCart, Package } from 'lucide-react';

export default function CartPage() {
  const queryClient = useQueryClient();
  const [updatingItems, setUpdatingItems] = useState<Set<string>>(new Set());

  // Fetch cart data
  const { data: cart, isLoading, error } = useQuery<Cart>({
    queryKey: ['cart'],
    queryFn: async () => {
      return await cartService.getCart();
    },
    refetchOnWindowFocus: true,
    staleTime: 0, // Always fetch fresh data
  });

  // Listen for cart updates from shared cart service
  useEffect(() => {
    const handleCartUpdate = () => {
      queryClient.invalidateQueries({ queryKey: ['cart'] });
    };

    // Listen for cart updates using custom event
    window.addEventListener('cartUpdate', handleCartUpdate as EventListener);

    return () => {
      window.removeEventListener('cartUpdate', handleCartUpdate as EventListener);
    };
  }, [queryClient]);

  // Update item quantity mutation
  const updateQuantityMutation = useMutation({
    mutationFn: ({ itemId, quantity }: { itemId: string; quantity: number }) =>
      cartService.updateCartItem(itemId, quantity),
    onMutate: ({ itemId }: { itemId: string; quantity: number }) => {
      setUpdatingItems(prev => new Set(prev).add(itemId));
    },
    onSettled: (_data: unknown, _error: unknown, { itemId }: { itemId: string; quantity: number }) => {
      setUpdatingItems(prev => {
        const newSet = new Set(prev);
        newSet.delete(itemId);
        return newSet;
      });
      queryClient.invalidateQueries({ queryKey: ['cart'] });
    },
  });

  // Remove item mutation
  const removeItemMutation = useMutation({
    mutationFn: (itemId: string) => cartService.removeCartItem(itemId),
    onMutate: (itemId: string) => {
      setUpdatingItems(prev => new Set(prev).add(itemId));
    },
    onSettled: (_data: unknown, _error: unknown, itemId: string) => {
      setUpdatingItems(prev => {
        const newSet = new Set(prev);
        newSet.delete(itemId);
        return newSet;
      });
      queryClient.invalidateQueries({ queryKey: ['cart'] });
    },
  });

  // Clear cart mutation
  const clearCartMutation = useMutation({
    mutationFn: cartService.clearCart,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['cart'] });
    },
  });

  const handleUpdateQuantity = (itemId: string, quantity: number) => {
    updateQuantityMutation.mutate({ itemId, quantity });
  };

  const handleRemoveItem = (itemId: string) => {
    removeItemMutation.mutate(itemId);
  };

  const handleClearCart = () => {
    if (window.confirm('Are you sure you want to clear your cart?')) {
      clearCartMutation.mutate();
    }
  };

  const handleCheckout = () => {
    // TODO: Implement checkout logic
    alert('Checkout functionality will be implemented later!');
  };

  if (isLoading) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-gray-50 to-gray-100">
        <CartHeader itemCount={0} />
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="animate-pulse space-y-6">
            {Array.from({ length: 3 }).map((_, index) => (
              <div key={index} className="bg-white rounded-xl p-6 shadow-sm">
                <div className="flex space-x-4">
                  <div className="w-20 h-20 bg-gray-200 rounded-lg"></div>
                  <div className="flex-1 space-y-2">
                    <div className="h-4 bg-gray-200 rounded w-3/4"></div>
                    <div className="h-4 bg-gray-200 rounded w-1/2"></div>
                    <div className="h-4 bg-gray-200 rounded w-1/4"></div>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-gray-50 to-gray-100">
        <CartHeader itemCount={0} />
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="text-center py-12">
            <ShoppingCart className="mx-auto h-16 w-16 text-gray-300 mb-4" />
            <h3 className="text-lg font-medium text-gray-900 mb-2">Failed to load cart</h3>
            <p className="text-gray-500 mb-4">There was an error loading your cart. Please try again.</p>
            <button
              onClick={() => window.location.reload()}
              className="text-blue-600 hover:text-blue-700 font-medium"
            >
              Retry
            </button>
          </div>
        </div>
      </div>
    );
  }

  if (!cart || cart.items.length === 0) {
    console.log('Cart is empty or null:', cart);
    return (
      <div className="min-h-screen bg-gradient-to-br from-gray-50 to-gray-100">
        <CartHeader itemCount={0} />
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="text-center py-12">
            <Package className="mx-auto h-24 w-24 text-gray-300 mb-6" />
            <h3 className="text-2xl font-medium text-gray-900 mb-4">Your cart is empty</h3>
            <p className="text-gray-500 mb-8 text-lg">Start shopping to add items to your cart!</p>
            <a
              href="http://localhost:3000"
              className="inline-flex items-center px-6 py-3 bg-blue-600 text-white font-medium rounded-lg hover:bg-blue-700 transition-colors"
            >
              <ShoppingCart className="h-5 w-5 mr-2" />
              Continue Shopping
            </a>
          </div>
        </div>
      </div>
    );
  }

  console.log('Final cart data before render:', cart);

  return (
    <div className="min-h-screen bg-gradient-to-br from-gray-50 to-gray-100">
      <CartHeader 
        itemCount={cart.totalItems} 
        onClearCart={handleClearCart}
      />
      
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-8">
          {/* Cart Items */}
          <div className="lg:col-span-2 space-y-6">
            <h2 className="text-2xl font-bold text-gray-900 mb-6">
              Cart Items ({cart.totalItems})
            </h2>
            
            {cart.items.map((item) => (
              <CartItemComponent
                key={item.id}
                item={item}
                onUpdateQuantity={handleUpdateQuantity}
                onRemoveItem={handleRemoveItem}
                isUpdating={updatingItems.has(item.id)}
              />
            ))}
          </div>

          {/* Cart Summary */}
          <div className="lg:col-span-1">
            <CartSummary 
              cart={cart} 
              onCheckout={handleCheckout}
            />
          </div>
        </div>
      </div>
    </div>
  );
}
