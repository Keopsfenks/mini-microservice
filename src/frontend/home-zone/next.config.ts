import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  async rewrites() {
    return [
      {
        source: '/api/:path*',
        destination: process.env.NODE_ENV === 'production' 
          ? 'http://api-gateway:5000/api/:path*'  // Docker internal network
          : 'http://localhost:5000/api/:path*'   // Local development
      },
      // Multi-zone rewrite for cart - exact match first
      {
        source: '/cart',
        destination: process.env.NODE_ENV === 'production'
          ? 'http://cart-zone:3001/'           // Docker internal network
          : 'http://localhost:3001/'           // Local development
      },
      {
        source: '/cart/:path*',
        destination: process.env.NODE_ENV === 'production'
          ? 'http://cart-zone:3001/:path*'      // Docker internal network
          : 'http://localhost:3001/:path*'      // Local development
      },
      // Admin zone rewrites
      {
        source: '/admin',
        destination: process.env.NODE_ENV === 'production'
          ? 'http://admin-zone:3002/'           // Docker internal network
          : 'http://localhost:3002/'           // Local development
      },
      {
        source: '/admin/:path*',
        destination: process.env.NODE_ENV === 'production'
          ? 'http://admin-zone:3002/:path*'     // Docker internal network
          : 'http://localhost:3002/:path*'      // Local development
      }
    ];
  },

  // CORS ve proxy ayarları
  async headers() {
    return [
      {
        source: '/:path*',
        headers: [
          {
            key: 'Access-Control-Allow-Origin',
            value: '*',
          },
          {
            key: 'Access-Control-Allow-Methods',
            value: 'GET, POST, PUT, DELETE, OPTIONS',
          },
          {
            key: 'Access-Control-Allow-Headers',
            value: 'Content-Type, Authorization',
          },
        ],
      },
    ];
  },
  
  // Multi-Zone configuration - Production'da basePath kaldırıldı
  basePath: '', // Hem development hem production'da boş
  assetPrefix: '', // Hem development hem production'da boş
  
  // Enable standalone output for Docker
  output: 'standalone',
  
  // Production optimizations
  poweredByHeader: false,
  compress: true,
  
  experimental: {
    optimizePackageImports: ['lucide-react'],
  },
  
  transpilePackages: ['@tanstack/react-query'],

  env: {
    API_GATEWAY_URL: process.env.NODE_ENV === 'production' 
      ? 'http://api-gateway:5000' 
      : 'http://localhost:5000',
    CART_ZONE_URL: process.env.NODE_ENV === 'production'
      ? '/cart'
      : 'http://localhost:3001',
    ADMIN_ZONE_URL: process.env.NODE_ENV === 'production'
      ? '/admin'
      : 'http://localhost:3002'
  },

  // TypeScript config
  typescript: {
    ignoreBuildErrors: false,
  },
  
  // ESLint config
  eslint: {
    ignoreDuringBuilds: false,
  },
};

export default nextConfig;
