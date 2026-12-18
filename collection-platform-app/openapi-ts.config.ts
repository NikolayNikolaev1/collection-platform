import { defineConfig } from '@hey-api/openapi-ts';

export default defineConfig({
  input: './openapi/openapi.json',
  output: {
    path: './src/app/core/api',
    format: 'prettier', // Keeps generated types clean if Prettier is installed
  },
  // Emits ONLY TypeScript interfaces/types so your zoneless httpResource() stores stay lightweight
  plugins: ['@hey-api/typescript'],
});
