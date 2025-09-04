import { apiClient } from './api';

export interface Category {
  id: string;
  name: string;
  description?: string;
  color?: string;
  icon?: string;
  parentCategoryId?: string;
  parentCategory?: Category;
  createdAt: string;
  updatedAt: string;
}

export interface CategoryDto {
  id: string;
  name: string;
  description?: string;
  color?: string;
  icon?: string;
  parentCategoryId?: string;
  parentCategory?: CategoryDto;
}

export interface ProductStatusDto {
  variantType: 'Color' | 'Size' | 'Material' | 'Style' | 'Length' | 'Weight' | 'Volume' | 'Capacity';
  value: string;
}

export interface VariantDto {
  id: string;
  productId: string;
  sku: string;
  barcode: string;
  stock: {
    quantity: number;
    status: 'InStock' | 'OutOfStock' | 'LowStock';
  };
  brand: string;
  guarantee: number;
  purchasePrice: number;
  salePrice: number;
  minimumStock: number;
  unit: string;
  createdAt: string;
  updatedAt: string;
}

export interface ProductDto {
  id: string;
  categoryId?: string;
  category?: CategoryDto;
  name: string;
  description?: string;
  type: ProductStatusDto;
  basePrice: number;
  barcode?: string;
  brand?: string;
  variantCount: number;
}

// Legacy interfaces for backward compatibility
export interface ProductStatus {
  variantType: 'Color' | 'Size' | 'Material' | 'Style' | 'Length' | 'Weight' | 'Volume' | 'Capacity';
  value: string;
}

export interface Product {
  id: string;
  name: string;
  description?: string;
  categoryId?: string;
  category?: Category;
  type: ProductStatus;
  basePrice: number;
  barcode?: string;
  brand?: string;
  createdAt: string;
  updatedAt: string;
}

export interface Stock {
  quantity: number;
  status: 'InStock' | 'OutOfStock' | 'LowStock';
}

export interface Variant {
  id: string;
  productId: string;
  product?: Product;
  sku: string;
  barcode: string;
  stock: Stock;
  brand: string;
  guarantee: number;
  purchasePrice: number;
  salePrice: number;
  minimumStock: number;
  unit: string;
  createdAt: string;
  updatedAt: string;
}

export interface ProductWithVariants extends Product {
  variants: Variant[];
}

class CatalogService {
  // Categories
  async getCategories(): Promise<Category[]> {
    const response = await apiClient.get<Category[]>('/api/odata/categories');
    return response.data;
  }

  async getCategory(id: string): Promise<Category> {
    const response = await apiClient.get<Category>(`/api/categories/${id}`);
    return response.data;
  }

  // Products
  async getProducts(categoryId?: string, page = 1, limit = 10): Promise<{
    data: Product[];
    total: number;
    page: number;
    limit: number;
  }> {
    const skip = (page - 1) * limit;

    const params = new URLSearchParams({
      $top: limit.toString(),
      $skip: skip.toString(),
      $count: "true",
    });

    if (categoryId) {
      params.append("$filter", `categoryId eq ${categoryId}`);
    }

    const response = await apiClient.get(`/api/odata/products?${params.toString()}`);
    // Backend'den data.data olarak geliyor, o yüzden extract ediyoruz
    return response.data.data || response.data;
  }

  async getProduct(id: string): Promise<Product> {
    const response = await apiClient.get<Product>(`/api/products/${id}`);
    return response.data;
  }

  async getProductWithVariants(id: string): Promise<ProductDto> {
    const response = await apiClient.get(`/api/products/${id}`);
    console.log('Raw API response:', response);
    console.log('Response data:', response.data);
    console.log('Response data.data:', response.data.data);
    
    // Backend'den data.data olarak geliyor, o yüzden extract ediyoruz
    const result = response.data.data || response.data;
    console.log('Final extracted product:', result);
    return result;
  }

  // Variants
  async getVariants(productId: string): Promise<Variant[]> {
    const response = await apiClient.get<Variant[]>(`/api/products/${productId}/variants`);
    return response.data;
  }

  async getVariant(id: string): Promise<Variant> {
    const response = await apiClient.get<Variant>(`/api/variants/${id}`);
    return response.data;
  }

  // Search
  async searchProducts(query: string, page = 1, limit = 10): Promise<{
    data: Product[];
    total: number;
    page: number;
    limit: number;
  }> {
    const skip = (page - 1) * limit;

    const params = new URLSearchParams({
      $filter: `contains(Name,'${query}')`,
      $top: limit.toString(),
      $skip: skip.toString(),
      $count: "true",
    });

    const response = await apiClient.get(`/api/products/search?${params.toString()}`);
    // Backend'den data.data olarak geliyor, o yüzden extract ediyoruz
    return response.data.data || response.data;
  }
}

export const catalogService = new CatalogService();
