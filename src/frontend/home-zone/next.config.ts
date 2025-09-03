import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  async rewrites() {
    return [
      {
        source: '/api/:path*',
        destination: 'http://localhost:5000/api/:path*' // API Gateway
      }
    ];
  },
  // Multi-Zone configuration
  basePath: '',
  assetPrefix: process.env.NODE_ENV === 'production' ? '/home' : '',
  experimental: {
    outputFileTracingRoot: undefined,
  },
  env: {
    API_GATEWAY_URL: process.env.API_GATEWAY_URL || 'http://localhost:5000',
  }
};

export default nextConfig;
