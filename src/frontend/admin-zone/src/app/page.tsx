'use client';

import { AuthGuard } from '@/components/AuthGuard';
import { Header } from '@/components/Header';
import { Plus, Package, Folder } from 'lucide-react';
import Link from 'next/link';

export default function DashboardPage() {
  return (
    <AuthGuard requireAdmin={true}>
      <div className="min-h-screen bg-gray-50">
        <Header />
        
        <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
          <div className="mb-8">
            <h2 className="text-3xl font-bold text-gray-900">Admin Dashboard</h2>
            <p className="mt-2 text-gray-600">Manage categories and products</p>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
            {/* Categories Management */}
            <div className="bg-white rounded-lg shadow-md p-6 hover:shadow-lg transition-shadow duration-200">
              <div className="flex items-center justify-between mb-4">
                <div className="flex items-center space-x-3">
                  <div className="bg-blue-100 p-2 rounded-lg">
                    <Folder className="h-6 w-6 text-blue-600" />
                  </div>
                  <div>
                    <h3 className="text-lg font-semibold text-gray-900">Categories</h3>
                    <p className="text-sm text-gray-600">Manage product categories</p>
                  </div>
                </div>
              </div>
              
              <div className="space-y-3">
                <Link
                  href="/categories"
                  className="block w-full text-left px-4 py-2 text-sm font-medium text-gray-700 bg-gray-50 hover:bg-gray-100 rounded-md transition-colors duration-200"
                >
                  View All Categories
                </Link>
                <Link
                  href="/categories/create"
                  className="flex items-center justify-center w-full px-4 py-2 text-sm font-medium text-white bg-blue-600 hover:bg-blue-700 rounded-md transition-colors duration-200"
                >
                  <Plus className="h-4 w-4 mr-2" />
                  Add New Category
                </Link>
              </div>
            </div>

            {/* Products Management */}
            <div className="bg-white rounded-lg shadow-md p-6 hover:shadow-lg transition-shadow duration-200">
              <div className="flex items-center justify-between mb-4">
                <div className="flex items-center space-x-3">
                  <div className="bg-green-100 p-2 rounded-lg">
                    <Package className="h-6 w-6 text-green-600" />
                  </div>
                  <div>
                    <h3 className="text-lg font-semibold text-gray-900">Products</h3>
                    <p className="text-sm text-gray-600">Manage product catalog</p>
                  </div>
                </div>
              </div>
              
              <div className="space-y-3">
                <Link
                  href="/products"
                  className="block w-full text-left px-4 py-2 text-sm font-medium text-gray-700 bg-gray-50 hover:bg-gray-100 rounded-md transition-colors duration-200"
                >
                  View All Products
                </Link>
                <Link
                  href="/products/create"
                  className="flex items-center justify-center w-full px-4 py-2 text-sm font-medium text-white bg-green-600 hover:bg-green-700 rounded-md transition-colors duration-200"
                >
                  <Plus className="h-4 w-4 mr-2" />
                  Add New Product
                </Link>
              </div>
            </div>
          </div>

          {/* Quick Stats */}
          <div className="mt-8 bg-white rounded-lg shadow-md p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">Quick Actions</h3>
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
              <Link
                href="/categories/create"
                className="flex items-center justify-center p-4 bg-blue-50 text-blue-700 rounded-lg hover:bg-blue-100 transition-colors duration-200"
              >
                <Plus className="h-5 w-5 mr-2" />
                Add Category
              </Link>
              <Link
                href="/products/create"
                className="flex items-center justify-center p-4 bg-green-50 text-green-700 rounded-lg hover:bg-green-100 transition-colors duration-200"
              >
                <Plus className="h-5 w-5 mr-2" />
                Add Product
              </Link>
              <Link
                href="/categories"
                className="flex items-center justify-center p-4 bg-gray-50 text-gray-700 rounded-lg hover:bg-gray-100 transition-colors duration-200"
              >
                <Folder className="h-5 w-5 mr-2" />
                Manage Categories
              </Link>
              <Link
                href="/products"
                className="flex items-center justify-center p-4 bg-gray-50 text-gray-700 rounded-lg hover:bg-gray-100 transition-colors duration-200"
              >
                <Package className="h-5 w-5 mr-2" />
                Manage Products
              </Link>
            </div>
          </div>
        </main>
      </div>
    </AuthGuard>
  );
}
