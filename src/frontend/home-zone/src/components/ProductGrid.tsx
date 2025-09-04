'use client';

import { Product } from '@/lib/catalog';
import { cartService } from '@/lib/cart';
import { ShoppingCart, Eye, Plus } from 'lucide-react';
import Link from 'next/link';
import { useState } from 'react';

interface ProductGridProps {
  products: Product[];
  isLoading?: boolean;
}

export function ProductGrid({ products, isLoading }: ProductGridProps) {
  const [addingToCart, setAddingToCart] = useState<string | null>(null);

  const handleAddToCart = async (product: Product) => {
    setAddingToCart(product.id);
    try {
      cartService.addToCart({
        productId: product.id,
        productName: product.name,
        price: product.basePrice,
        quantity: 1,
        brand: product.brand || 'Unknown'
      });
    } catch {
      // Silent error handling for production
    } finally {
      setAddingToCart(null);
    }
  };
  if (isLoading) {
    return (
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
        {Array.from({ length: 8 }).map((_, index) => (
          <div key={index} className="animate-pulse">
            <div className="bg-gray-200 aspect-square rounded-lg mb-4"></div>
            <div className="h-4 bg-gray-200 rounded mb-2"></div>
            <div className="h-4 bg-gray-200 rounded w-2/3 mb-2"></div>
            <div className="h-6 bg-gray-200 rounded w-1/3"></div>
          </div>
        ))}
      </div>
    );
  }

  if (products.length === 0) {
    return (
      <div className="text-center py-12">
        <div className="mx-auto h-12 w-12 text-gray-400 mb-4">
          <ShoppingCart className="h-full w-full" />
        </div>
        <h3 className="text-lg font-medium text-gray-900 mb-2">No products found</h3>
        <p className="text-gray-500">Try adjusting your search or browse different categories.</p>
      </div>
    );
  }

  return (
    <div>
      <div className="flex justify-between items-center mb-6">
        <h2 className="text-2xl font-bold text-gray-900">Products</h2>
        <span className="text-sm text-gray-500">{products.length} products</span>
      </div>
      
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
        {products.map((product) => {
          console.log('Product item:', product, 'ID:', product.id);
          return (
          <div
            key={product.id}
            className="bg-white rounded-lg shadow-md overflow-hidden hover:shadow-lg transition-shadow duration-300 group"
          >
            {/* Product Image */}
            <div className="relative aspect-square bg-gray-100">
              <div className="w-full h-full flex items-center justify-center">
                <ShoppingCart className="h-16 w-16 text-gray-300" />
              </div>
              
              {/* Action Buttons Overlay */}
              <div className="absolute inset-0 bg-black bg-opacity-50 opacity-0 group-hover:opacity-100 transition-opacity duration-300 flex items-center justify-center space-x-3">
                <Link 
                  href={product.id ? `/product/${product.id}` : '#'}
                  className="bg-white p-2 rounded-full hover:bg-gray-100 transition-colors"
                  title="View Details"
                  onClick={(e) => {
                    if (!product.id) {
                      e.preventDefault();
                      console.error('Product ID is missing:', product);
                    }
                  }}
                >
                  <Eye className="h-5 w-5 text-gray-700" />
                </Link>
                <button
                  onClick={(e) => {
                    e.preventDefault();
                    handleAddToCart(product);
                  }}
                  disabled={addingToCart === product.id}
                  className="bg-blue-600 p-2 rounded-full hover:bg-blue-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
                  title="Add to Cart"
                >
                  {addingToCart === product.id ? (
                    <div className="h-5 w-5 border-2 border-white border-t-transparent rounded-full animate-spin" />
                  ) : (
                    <Plus className="h-5 w-5 text-white" />
                  )}
                </button>
              </div>
            </div>

            {/* Product Info */}
            <div className="p-4">
              <h3 className="font-semibold text-gray-900 mb-1 line-clamp-2">
                {product.name}
              </h3>
              {product.description && (
                <p className="text-sm text-gray-600 mb-2 line-clamp-2">
                  {product.description}
                </p>
              )}
              <div className="flex items-center justify-between">
                <span className="text-lg font-bold text-blue-600">
                  ${product.basePrice.toFixed(2)}
                </span>
                <button
                  onClick={() => handleAddToCart(product)}
                  disabled={addingToCart === product.id}
                  className="bg-blue-600 text-white px-3 py-1 rounded-md text-sm hover:bg-blue-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center space-x-1"
                >
                  {addingToCart === product.id ? (
                    <>
                      <div className="h-4 w-4 border-2 border-white border-t-transparent rounded-full animate-spin" />
                      <span>Adding...</span>
                    </>
                  ) : (
                    <>
                      <Plus className="h-4 w-4" />
                      <span>Add</span>
                    </>
                  )}
                </button>
              </div>
            </div>
          </div>
        );
        })}
      </div>
    </div>
  );
}
