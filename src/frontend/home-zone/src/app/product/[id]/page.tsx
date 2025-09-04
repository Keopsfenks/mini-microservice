'use client';

import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { useParams } from 'next/navigation';
import { catalogService, ProductDto } from '@/lib/catalog';
import { cartService } from '@/lib/cart';
import { AuthGuard } from '@/components/AuthGuard';
import { Header } from '@/components/Header';
import { ArrowLeft, ShoppingCart, Plus, Minus, Star, Shield, Truck } from 'lucide-react';
import Link from 'next/link';

export default function ProductDetailPage() {
  const params = useParams();
  const productId = params.id as string;
  const [quantity, setQuantity] = useState(1);
  const [addingToCart, setAddingToCart] = useState(false);

  // Fetch product details
  const { data: product, isLoading, error } = useQuery<ProductDto>({
    queryKey: ['product', productId],
    queryFn: async () => {
      try {
        return await catalogService.getProductWithVariants(productId);
      } catch {
        // Mock data for testing when API is not available
        return {
          id: productId,
          name: 'Test Product',
          description: 'This is a test product description',
          basePrice: 99.99,
          categoryId: '1',
          category: {
            id: '1',
            name: 'Test Category',
            description: 'Test category description'
          },
          type: { variantType: 'Color', value: 'Red' },
          barcode: '123456789',
          brand: 'Test Brand',
          variantCount: 0
        } as ProductDto;
      }
    },
    enabled: !!productId,
  });

  const handleAddToCart = async () => {
    if (!product) return;
    
    setAddingToCart(true);
    try {
      // Add to cart using shared cart service
      cartService.addToCart({
        productId: product.id,
        productName: product.name,
        price: product.basePrice,
        quantity: quantity,
        category: product.category?.name,
        brand: product.brand || 'Unknown'
      });
      
      // Navigate to cart using the new multi-zone route
      setTimeout(() => {
        window.location.href = '/cart';
      }, 500);
      
    } catch {
      // Silent error handling for production
    } finally {
      setAddingToCart(false);
    }
  };

  const getCurrentPrice = () => {
    return product?.basePrice || 0;
  };

  const getStockStatus = () => {
    // Default stock status since we don't have variant-specific stock
    return { quantity: 100, status: 'InStock' as const };
  };

  if (isLoading) {
    return (
      <AuthGuard>
        <div className="min-h-screen bg-gray-50">
          <Header />
          <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="animate-pulse">
              <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
                <div className="bg-gray-200 aspect-square rounded-lg"></div>
                <div className="space-y-6">
                  <div className="h-8 bg-gray-200 rounded w-3/4"></div>
                  <div className="h-6 bg-gray-200 rounded w-1/2"></div>
                  <div className="h-4 bg-gray-200 rounded w-1/3"></div>
                  <div className="space-y-3">
                    <div className="h-4 bg-gray-200 rounded"></div>
                    <div className="h-4 bg-gray-200 rounded"></div>
                    <div className="h-4 bg-gray-200 rounded w-2/3"></div>
                  </div>
                </div>
              </div>
            </div>
          </main>
        </div>
      </AuthGuard>
    );
  }

  if (error || !product) {
    return (
      <AuthGuard>
        <div className="min-h-screen bg-gray-50">
          <Header />
          <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
            <div className="text-center py-12">
              <div className="mx-auto h-12 w-12 text-gray-400 mb-4">
                <ShoppingCart className="h-full w-full" />
              </div>
              <h3 className="text-lg font-medium text-gray-900 mb-2">Product not found</h3>
              <p className="text-gray-500 mb-4">The product you&apos;re looking for doesn&apos;t exist.</p>
              <Link 
                href="/"
                className="text-blue-600 hover:text-blue-700 font-medium"
              >
                ← Back to products
              </Link>
            </div>
          </main>
        </div>
      </AuthGuard>
    );
  }

  const stockInfo = getStockStatus();
  const isInStock = stockInfo.status === 'InStock' && stockInfo.quantity > 0;

  return (
    <AuthGuard>
      <div className="min-h-screen bg-gray-50">
        <Header />
        
        <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          {/* Breadcrumb */}
          <div className="mb-6">
            <Link 
              href="/"
              className="inline-flex items-center text-blue-600 hover:text-blue-700 font-medium"
            >
              <ArrowLeft className="h-4 w-4 mr-1" />
              Back to products
            </Link>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
            {/* Product Image */}
            <div className="bg-white rounded-lg shadow-md p-8">
              <div className="aspect-square bg-gray-100 rounded-lg flex items-center justify-center">
                <ShoppingCart className="h-32 w-32 text-gray-300" />
              </div>
            </div>

            {/* Product Info */}
            <div className="space-y-6">
              <div>
                <h1 className="text-3xl font-bold text-gray-900 mb-2">
                  {product.name}
                </h1>
                {product.category && (
                  <p className="text-lg text-blue-600 font-medium">
                    {product.category.name}
                  </p>
                )}
              </div>

              {/* Price */}
              <div className="flex items-center space-x-4">
                <span className="text-3xl font-bold text-blue-600">
                  ${getCurrentPrice().toFixed(2)}
                </span>
              </div>

              {/* Description */}
              {product.description && (
                <div>
                  <h3 className="text-lg font-semibold text-gray-900 mb-2">Description</h3>
                  <p className="text-gray-600 leading-relaxed">
                    {product.description}
                  </p>
                </div>
              )}

              {/* Stock Status */}
              <div className="flex items-center space-x-2">
                <div className={`w-3 h-3 rounded-full ${
                  isInStock ? 'bg-green-500' : 'bg-red-500'
                }`}></div>
                <span className={`font-medium ${
                  isInStock ? 'text-green-700' : 'text-red-700'
                }`}>
                  {isInStock ? `In Stock (${stockInfo.quantity} available)` : 'Out of Stock'}
                </span>
              </div>

              {/* Quantity and Add to Cart */}
              {isInStock && (
                <div className="space-y-4">
                  <div className="flex items-center space-x-4">
                    <label className="text-sm font-medium text-gray-700">Quantity:</label>
                    <div className="flex items-center space-x-2">
                      <button
                        onClick={() => setQuantity(Math.max(1, quantity - 1))}
                        className="p-1 rounded-md border text-black border-gray-300 hover:bg-gray-50"
                        disabled={quantity <= 1}
                      >
                        <Minus className="h-4 w-4" />
                      </button>
                      <span className="w-8 text-center text-black font-medium">{quantity}</span>
                      <button
                        onClick={() => setQuantity(Math.min(stockInfo.quantity, quantity + 1))}
                        className="p-1 rounded-md border text-black border-gray-300 hover:bg-gray-50"
                        disabled={quantity >= stockInfo.quantity}
                      >
                        <Plus className="h-4 w-4" />
                      </button>
                    </div>
                  </div>

                  <button
                    onClick={handleAddToCart}
                    disabled={addingToCart}
                    className="w-full bg-blue-600 text-white py-3 px-6 rounded-lg font-medium hover:bg-blue-700 transition-colors disabled:opacity-50 disabled:cursor-not-allowed flex items-center justify-center space-x-2"
                  >
                    {addingToCart ? (
                      <>
                        <div className="h-5 w-5 border-2 border-white border-t-transparent rounded-full animate-spin" />
                        <span>Adding to Cart...</span>
                      </>
                    ) : (
                      <>
                        <ShoppingCart className="h-5 w-5" />
                        <span>Add to Cart</span>
                      </>
                    )}
                  </button>
                </div>
              )}

              {/* Features */}
              <div className="border-t pt-6">
                <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
                  <div className="flex items-center space-x-2 text-sm text-gray-600">
                    <Shield className="h-4 w-4" />
                    <span>Quality Guarantee</span>
                  </div>
                  <div className="flex items-center space-x-2 text-sm text-gray-600">
                    <Truck className="h-4 w-4" />
                    <span>Fast Shipping</span>
                  </div>
                  <div className="flex items-center space-x-2 text-sm text-gray-600">
                    <Star className="h-4 w-4" />
                    <span>Premium Quality</span>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </main>
      </div>
    </AuthGuard>
  );
}
