import Cookies from 'js-cookie';
import { apiClient } from './api';

export interface LoginCredentials {
  email: string;
  password: string;
}

export interface RegisterCredentials {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  username: string;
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
  role?: string;
}

// JWT decode utility function
function parseJwt(token: string) {
  try {
    const base64Url = token.split('.')[1];
    const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
    const jsonPayload = decodeURIComponent(window.atob(base64).split('').map(function(c) {
      return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
    }).join(''));
    return JSON.parse(jsonPayload);
  } catch {
    return null;
  }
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

  async register(credentials: RegisterCredentials): Promise<User> {
    const response = await apiClient.post<User>('/api/auth/register', credentials);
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
      window.location.href = '/auth/login';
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

  isAdmin(): boolean {
    const accessToken = Cookies.get('accessToken');
    if (!accessToken) return false;

    try {
      // JWT token'dan role claim'ini al
      const payload = parseJwt(accessToken);
      if (!payload) return false;

      // ClaimTypes.Role karşılığı "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
      const roleClaim = payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
      
      if (Array.isArray(roleClaim)) {
        // Birden fazla rol varsa array olarak gelir
        return roleClaim.includes('admin') || roleClaim.includes('mod');
      } else if (typeof roleClaim === 'string') {
        // Tek rol varsa string olarak gelir
        return roleClaim === 'admin' || roleClaim === 'mod';
      }

      return false;
    } catch (error) {
      console.error('Error parsing JWT token:', error);
      return false;
    }
  }

  getAccessToken(): string | undefined {
    return Cookies.get('accessToken');
  }

  getRefreshToken(): string | undefined {
    return Cookies.get('refreshToken');
  }
}

export const authService = new AuthService();
