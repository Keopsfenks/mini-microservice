import Cookies from 'js-cookie';
import { apiClient } from './api';

export interface LoginCredentials {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  user: {
    id: string;
    email: string;
    firstName: string;
    lastName: string;
  };
}

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
}

class AuthService {
  async login(credentials: LoginCredentials): Promise<LoginResponse> {
    const response = await apiClient.post<LoginResponse>('/api/auth/login', credentials);
    
    const { accessToken, refreshToken, user } = response.data.data;
    Cookies.set('accessToken', accessToken, { expires: 1 }); // 1 day
    Cookies.set('refreshToken', refreshToken, { expires: 7 }); // 7 days
    Cookies.set('user', JSON.stringify(user), { expires: 7 });
    
    return response.data;
  }

  async logout(): Promise<void> {
    try {
      await apiClient.post('/api/auth/logout', {
        refreshToken: this.getRefreshToken(),
      });
    } catch (error) {
      console.error('Logout error:', error);
    } finally {
      Cookies.remove('accessToken');
      Cookies.remove('refreshToken');
      Cookies.remove('user');
      window.location.href = '/login';
    }
  }

  getCurrentUser(): User | null {
    const userCookie = Cookies.get('user');
    if (userCookie) {
      try {
        return JSON.parse(userCookie);
      } catch (error) {
        console.error('Error parsing user cookie:', error);
        return null;
      }
    }
    return null;
  }

  isAuthenticated(): boolean {
    const accessToken = Cookies.get('accessToken');
    return !!accessToken;
  }

  getAccessToken(): string | undefined {
    return Cookies.get('accessToken');
  }

  getRefreshToken(): string | undefined {
    return Cookies.get('refreshToken');
  }
}

export const authService = new AuthService();
