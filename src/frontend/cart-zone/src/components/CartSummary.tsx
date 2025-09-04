'use client';

import { CreditCard, ShoppingBag } from 'lucide-react';
import { Cart } from '@/lib/cart';

interface CartSummaryProps {
  cart: Cart;
  onCheckout?: () => void;
}

export function CartSummary({ cart, onCheckout }: CartSummaryProps) {
  const subtotal = cart.totalPrice;
  const shipping = subtotal > 100 ? 0 : 10; // Free shipping over $100
  const tax = subtotal * 0.08; // 8% tax
  const total = subtotal + shipping + tax;

  return (
    <div className="bg-white rounded-xl shadow-lg border border-gray-200 p-6 sticky top-8">
      <h2 className="text-xl font-bold text-gray-900 mb-6 flex items-center space-x-2">
        <ShoppingBag className="h-5 w-5" />
        <span>Order Summary</span>
      </h2>

      <div className="space-y-4">
        {/* Subtotal */}
        <div className="flex justify-between text-gray-600">
          <span>Subtotal ({cart.totalItems} items)</span>
          <span>${subtotal.toFixed(2)}</span>
        </div>

        {/* Shipping */}
        <div className="flex justify-between text-gray-600">
          <span>Shipping</span>
          <span className={shipping === 0 ? 'text-green-600 font-medium' : ''}>
            {shipping === 0 ? 'FREE' : `$${shipping.toFixed(2)}`}
          </span>
        </div>

        {/* Tax */}
        <div className="flex justify-between text-gray-600">
          <span>Tax</span>
          <span>${tax.toFixed(2)}</span>
        </div>

        {/* Free shipping notice */}
        {shipping > 0 && (
          <div className="text-sm text-blue-600 bg-blue-50 p-3 rounded-lg">
            Add ${(100 - subtotal).toFixed(2)} more for free shipping!
          </div>
        )}

        <div className="border-t pt-4">
          <div className="flex justify-between text-lg font-bold text-gray-900">
            <span>Total</span>
            <span>${total.toFixed(2)}</span>
          </div>
        </div>

        {/* Checkout Button */}
        <button
          onClick={onCheckout}
          disabled={cart.items.length === 0}
          className="w-full bg-gradient-to-r from-blue-600 to-indigo-600 text-white py-3 px-6 rounded-lg font-semibold hover:from-blue-700 hover:to-indigo-700 disabled:from-gray-300 disabled:to-gray-400 disabled:cursor-not-allowed transition-all duration-200 flex items-center justify-center space-x-2 shadow-lg hover:shadow-xl"
        >
          <CreditCard className="h-5 w-5" />
          <span>Proceed to Checkout</span>
        </button>

        <p className="text-xs text-gray-500 text-center mt-3">
          Secure checkout powered by API Gateway
        </p>
      </div>
    </div>
  );
}
