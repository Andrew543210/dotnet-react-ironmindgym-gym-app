import react from '@vitejs/plugin-react';
import { defineConfig } from 'vitest/config';

const bar = { lines: 80, statements: 80, functions: 80, branches: 80 };

const folders = [
  'src/*.{ts,tsx}',
  'src/api/**',
  'src/components/**',
  'src/i18n/**',
  'src/pages/*.{ts,tsx}',
  ...['auth', 'dashboard', 'friends', 'nutrition', 'profile', 'progress', 'statistics'].map((page) => `src/pages/${page}/**`),
  'src/pages/workouts/*.{ts,tsx}',
  'src/pages/workouts/logger/**',
];

// In development /api goes to the .NET server on 5270, so the browser sees one origin, as in production.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    strictPort: true,
    proxy: { '/api': 'http://localhost:5270' },
  },
  build: {
    outDir: '../IronMindGym/wwwroot',
    emptyOutDir: true,
    // Libraries change less often than the app, so browsers keep them cached across releases.
    rolldownOptions: { output: { codeSplitting: { groups: [{ name: 'vendor', test: /node_modules/ }] } } },
  },
  test: {
    environment: 'jsdom',
    setupFiles: ['./src/test/setup.ts'],
    testTimeout: 20000,
    // A browser environment per core starves the pages that load on demand, so few workers share their modules.
    pool: 'vmThreads',
    maxWorkers: 4,
    // Without this a stylesheet imported in a test is empty, so the stylesheet tests would read nothing.
    css: { include: [/src\/styles\/.+\.css/] },
    coverage: {
      provider: 'v8',
      include: ['src/**/*.{ts,tsx}'],
      exclude: ['src/**/*.test.{ts,tsx}', 'src/test/**', 'src/main.tsx'],
      reporter: ['text-summary', 'text', 'cobertura'],
      // Each folder keeps the bar on its own, so a well-tested folder cannot hide one that is not.
      thresholds: {
        ...bar,
        ...Object.fromEntries(folders.map((folder) => [folder, bar])),
      },
    },
  },
});
