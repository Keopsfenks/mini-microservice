import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // Multi-zone configuration 
  basePath: '',  // Development'ta basePath kullanma
  assetPrefix: process.env.NODE_ENV === 'production' ? '/cart' : 'http://localhost:3001',
  
  // Standalone output for Docker
  output: 'standalone',
  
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
};

export default nextConfig;