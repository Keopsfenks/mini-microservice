'use client';

import { Category } from '@/lib/catalog';
import { Package } from 'lucide-react';
import Image from 'next/image';

interface CategoryGridProps {
  categories: Category[];
  onCategorySelect: (categoryId: string) => void;
  selectedCategoryId?: string;
}

export function CategoryGrid({ categories, onCategorySelect, selectedCategoryId }: CategoryGridProps) {
  return (
    <div className="mb-8">
      <h2 className="text-2xl font-bold text-gray-900 mb-6">Categories</h2>
      <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-6 gap-4">
        <button
          onClick={() => onCategorySelect('')}
          className={`p-4 rounded-lg border-2 transition-all duration-200 ${
            !selectedCategoryId
              ? 'border-blue-500 bg-blue-50 text-blue-700'
              : 'border-gray-200 hover:border-gray-300 hover:bg-gray-50'
          }`}
        >
          <div className="flex flex-col items-center space-y-2">
            <Package className="h-8 w-8" />
            <span className="text-sm font-medium">All Products</span>
          </div>
        </button>
        
        {categories.map((category) => (
          <button
            key={category.id}
            onClick={() => onCategorySelect(category.id)}
            className={`p-4 rounded-lg border-2 transition-all duration-200 ${
              selectedCategoryId === category.id
                ? 'border-blue-500 bg-blue-50 text-blue-700'
                : 'border-gray-200 hover:border-gray-300 hover:bg-gray-50'
            }`}
          >
            <div className="flex flex-col items-center space-y-2">
              <div className="w-12 h-12 bg-gray-200 rounded-full flex items-center justify-center">
                <Package className="h-6 w-6 text-gray-400" />
              </div>
              <span className="text-sm font-medium text-center">{category.name}</span>
              {category.description && (
                <span className="text-xs text-gray-500 text-center line-clamp-2">{category.description}</span>
              )}
            </div>
          </button>
        ))}
      </div>
    </div>
  );
}
