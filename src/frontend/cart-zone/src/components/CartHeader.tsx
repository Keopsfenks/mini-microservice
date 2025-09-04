'use client';

import { ShoppingCart, Home, Trash2 } from 'lucide-react';

interface CartHeaderProps {
  itemCount: number;
  onClearCart?: () => void;
}

export function CartHeader({ itemCount, onClearCart }: CartHeaderProps) {
  return (
    <header className="bg-white shadow-sm border-b border-gray-200">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between items-center h-16">
          {/* Logo and Navigation */}
          <div className="flex items-center space-x-8">
            <button 
              onClick={() => {
                // Check if we're in an iframe, if so navigate parent window
                if (window.parent !== window) {
                  window.parent.location.href = 'http://localhost:3000';
                } else {
                  window.location.href = 'http://localhost:3000';
                }
              }}
              className="flex items-center space-x-2 text-blue-600 hover:text-blue-700 transition-colors cursor-pointer"
            >
              <Home className="h-6 w-6" />
              <span className="font-semibold">Back to Products</span>
            </button>
            
            <div className="flex items-center space-x-2">
              <ShoppingCart className="h-8 w-8 text-blue-600" />
              <div>
                <h1 className="text-xl font-bold text-gray-900">Shopping Cart</h1>
                <p className="text-sm text-gray-500">{itemCount} items</p>
              </div>
            </div>
          </div>

          {/* Clear Cart Button */}
          {itemCount > 0 && onClearCart && (
            <button
              onClick={onClearCart}
              className="flex items-center space-x-2 px-4 py-2 text-red-600 hover:text-red-700 hover:bg-red-50 rounded-lg transition-colors"
            >
              <Trash2 className="h-4 w-4" />
              <span>Clear Cart</span>
            </button>
          )}
        </div>
      </div>
    </header>
  );
}
