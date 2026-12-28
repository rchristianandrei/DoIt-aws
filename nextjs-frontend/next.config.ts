import type { NextConfig } from "next";

const api = process.env.API_URL ?? "http://localhost:5000";

const nextConfig: NextConfig = {
  // output: "export",
  images: { unoptimized: true },
  turbopack: {
    rules: {
      "*.css": {
        loaders: ["@tailwindcss/turbopack"],
        as: "*.css",
      },
    },
  },
  async rewrites() {
    return ["/bff/:path*", "/api/:path*", "/signin-oidc"].map((source) => ({
      source,
      destination: `${api}${source}`,
    }));
  },
};

export default nextConfig;
