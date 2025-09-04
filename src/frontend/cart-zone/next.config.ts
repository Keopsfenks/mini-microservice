import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  async rewrites() {
    return [
      {
        source: '/api/:path*',
        destination: process.env.NODE_ENV === 'production' 
          ? 'http://api-gateway:80/api/:path*'  // Docker internal network
          : 'http://localhost:5000/api/:path*'   // Local development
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

  // Multi-zone configuration - Production'da basePath kaldırıldı
  basePath: '', // Hem development hem production'da boş
  assetPrefix: '', // Hem development hem production'da boş
 
  // Standalone output for Docker
  output: 'standalone',
  
  // Production optimizations
  poweredByHeader: false,
  compress: true,
 
  experimental: {
    optimizePackageImports: ['lucide-react']
  },
  
  transpilePackages: ['@tanstack/react-query'],

  env: {
    API_GATEWAY_URL: process.env.NODE_ENV === 'production' 
      ? 'http://api-gateway:80' 
      : 'http://localhost:5000'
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