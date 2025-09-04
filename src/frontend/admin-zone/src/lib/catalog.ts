import { apiClient } from './api';

export interface Category {
  id: string;
  name: string;
  description?: string;
  color?: string;
  icon?: string;
  parentCategoryId?: string;
  isActive?: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface Product {
  id: string;
  name: string;
  description?: string;
  categoryId?: string;
  basePrice: number;
  barcode?: string;
  brand?: string;
  type: {
    variantType: number;
    value: string;
  };
  createdAt: string;
  updatedAt: string;
}

export interface CreateCategoryRequest {
  name: string;
  description?: string;
  color?: string;
  icon?: string;
  parentCategoryId?: string;
}

export interface CreateProductRequest {
  name: string;
  description?: string;
  categoryId?: string;
  basePrice: number;
  barcode?: string;
  brand?: string;
  type: {
    variantType: number;
    value: string;
  };
}

class CatalogService {
  async getCategories(): Promise<Category[]> {
    const response = await apiClient.getOData<Category[]>('/api/odata/categories');
    return response.data;
  }

  async getCategory(id: string): Promise<Category> {
    const response = await apiClient.get<Category>(`/api/categories/${id}`);
    return response.data.data;
  }

  async createCategory(category: CreateCategoryRequest): Promise<Category> {
    const response = await apiClient.post<Category>('/api/categories', category);
    return response.data.data;
  }

  async updateCategory(id: string, category: Partial<CreateCategoryRequest>): Promise<Category> {
    const response = await apiClient.put<Category>(`/api/categories/${id}`, category);
    return response.data.data;
  }

  async deleteCategory(id: string): Promise<void> {
    await apiClient.delete(`/api/categories/${id}`);
  }

  async getProducts(categoryId?: string, page = 1, limit = 12): Promise<Product[]> {
    let url = `/api/odata/products?$skip=${(page - 1) * limit}&$top=${limit}`;
    if (categoryId) {
      url += `&$filter=categoryId eq ${categoryId}`;
    }
    const response = await apiClient.getOData<Product[]>(url);
    return response.data;
  }

  async getProduct(id: string): Promise<Product> {
    const response = await apiClient.get<Product>(`/api/products/${id}`);
    return response.data.data;
  }

  async createProduct(product: CreateProductRequest): Promise<Product> {
    const response = await apiClient.post<Product>('/api/products', product);
    return response.data.data;
  }

  async updateProduct(id: string, product: Partial<CreateProductRequest>): Promise<Product> {
    const response = await apiClient.put<Product>(`/api/products/${id}`, product);
    return response.data.data;
  }

  async deleteProduct(id: string): Promise<void> {
    await apiClient.delete(`/api/products/${id}`);
  }
}

export const catalogService = new CatalogService();
