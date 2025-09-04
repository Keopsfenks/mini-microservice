'use client';

import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { catalogService, Category, Product } from '@/lib/catalog';
import { AuthGuard } from '@/components/AuthGuard';
import { Header } from '@/components/Header';
import { CategoryGrid } from '@/components/CategoryGrid';
import { ProductGrid } from '@/components/ProductGrid';

interface ProductsResponse {
  data: Product[];
  total: number;
  page: number;
  limit: number;
}

type ProductsDataType = ProductsResponse | Product[];

export default function HomePage() {
  const [selectedCategoryId, setSelectedCategoryId] = useState<string>('');
  const [searchQuery, setSearchQuery] = useState<string>('');
  const [currentPage, setCurrentPage] = useState(1);
  const pageSize = 12;
  // Fetch categories
  const { data: categories = [] } = useQuery<Category[]>({
    queryKey: ['categories'],
    queryFn: catalogService.getCategories,
  });
  
  // Fetch products
  const { data: productsData, isLoading: productsLoading } = useQuery<ProductsDataType>({
    queryKey: ['products', selectedCategoryId, searchQuery, currentPage],
    queryFn: async () => {
      try {
        let result;
        if (searchQuery.trim()) {
          result = await catalogService.searchProducts(searchQuery, currentPage, pageSize);
        } else {
          result = await catalogService.getProducts(
            selectedCategoryId || undefined,
            currentPage,
            pageSize
          );
        }
        
        return result;
      } catch {
        // Mock data for testing when API is not available
        return {
          data: [],
          total: 0,
          page: 1,
          limit: pageSize
        };
      }
    },
    // Stale time to avoid unnecessary refetches
    staleTime: 30000, // 30 seconds
  });
  const handleCategorySelect = (categoryId: string) => {
    setSelectedCategoryId(categoryId);
    setSearchQuery('');
    setCurrentPage(1);
  };

  const handleSearch = (query: string) => {
    setSearchQuery(query);
    setSelectedCategoryId('');
    setCurrentPage(1);
  };


  return (
    <AuthGuard>
      <div className="min-h-screen bg-gray-50">
        <Header onSearch={handleSearch} />
        
        <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          {/* Search Results Header */}
          {searchQuery && (
            <div className="mb-6">
              <h2 className="text-2xl font-bold text-gray-900">
                Search Results for {searchQuery}
              </h2>
              <button
                onClick={() => {
                  setSearchQuery('');
                  setCurrentPage(1);
                }}
                className="text-blue-600 hover:text-blue-700 text-sm mt-1"
              >
                ← Clear search
              </button>
            </div>
          )}

          {/* Categories Grid */}
          {!searchQuery && (
            <CategoryGrid
              categories={categories}
              onCategorySelect={handleCategorySelect}
              selectedCategoryId={selectedCategoryId}
            />
          )}

          {/* Products Grid */}
          <ProductGrid
            products={Array.isArray(productsData) ? productsData : (productsData?.data || [])}
            isLoading={productsLoading}
          />

          {/* Pagination */}
          {productsData && !Array.isArray(productsData) && productsData.total > pageSize && (
            <div className="mt-8 flex justify-center">
              <div className="flex space-x-2">
                <button
                  onClick={() => setCurrentPage(prev => Math.max(1, prev - 1))}
                  disabled={currentPage === 1}
                  className="px-4 py-2 border border-gray-300 rounded-md text-sm font-medium text-gray-700 bg-white hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  Previous
                </button>
                
                <span className="px-4 py-2 text-sm text-gray-700">
                  Page {currentPage} of {Math.ceil(productsData.total / pageSize)}
                </span>
                
                <button
                  onClick={() => setCurrentPage(prev => prev + 1)}
                  disabled={currentPage >= Math.ceil(productsData.total / pageSize)}
                  className="px-4 py-2 border border-gray-300 rounded-md text-sm font-medium text-gray-700 bg-white hover:bg-gray-50 disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  Next
                </button>
              </div>
            </div>
          )}
        </main>
      </div>
    </AuthGuard>
  );
}
