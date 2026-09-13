import type { ComponentType } from 'react';
import type { RouteObject } from 'react-router';
import { Layout } from './components/Layout';
import { RequireSession } from './components/RequireSession';
import { RouteError } from './components/RouteError';
import { PageLoading } from './components/ui';
import { LoginPage } from './pages/auth/LoginPage';
import { RegisterPage } from './pages/auth/RegisterPage';
import { NotFoundPage } from './pages/NotFoundPage';

function page<M>(load: () => Promise<M>, name: keyof M): RouteObject['lazy'] {
  return async () => ({ Component: (await load())[name] as ComponentType });
}

export const routes: RouteObject[] = [
  {
    element: <Layout />,
    hydrateFallbackElement: <PageLoading />,
    // A failing page is replaced inside the layout, so the navigation stays usable.
    errorElement: <RouteError />,
    children: [
      {
        errorElement: <RouteError />,
        children: [
          { path: '/login', element: <LoginPage /> },
          { path: '/register', element: <RegisterPage /> },
          {
            element: <RequireSession />,
            children: [
              { path: '/', lazy: page(() => import('./pages/dashboard/DashboardPage'), 'DashboardPage') },
              { path: '/setup', lazy: page(() => import('./pages/SetupPage'), 'SetupPage') },
              { path: '/feed/:id', lazy: page(() => import('./pages/dashboard/FeedNotePage'), 'FeedNotePage') },
              { path: '/goals', lazy: page(() => import('./pages/GoalsPage'), 'GoalsPage') },
              { path: '/workouts', lazy: page(() => import('./pages/workouts/WorkoutHistoryPage'), 'WorkoutHistoryPage') },
              { path: '/workouts/new', lazy: page(() => import('./pages/workouts/WorkoutLoggerPage'), 'WorkoutLoggerPage') },
              { path: '/workouts/:id', lazy: page(() => import('./pages/workouts/WorkoutDetailsPage'), 'WorkoutDetailsPage') },
              { path: '/friends', lazy: page(() => import('./pages/friends/FriendsPage'), 'FriendsPage') },
              { path: '/friends/:friendId/workouts/:sessionId', lazy: page(() => import('./pages/friends/FriendWorkoutPage'), 'FriendWorkoutPage') },
              { path: '/friends/:friendId/progress', lazy: page(() => import('./pages/friends/FriendProgressPage'), 'FriendProgressPage') },
              { path: '/progress', lazy: page(() => import('./pages/progress/ProgressPage'), 'ProgressPage') },
              { path: '/progress/track', lazy: page(() => import('./pages/progress/TrackExercisePage'), 'TrackExercisePage') },
              { path: '/exercises', lazy: page(() => import('./pages/ExercisesPage'), 'ExercisesPage') },
              { path: '/nutrition', lazy: page(() => import('./pages/nutrition/NutritionPage'), 'NutritionPage') },
              { path: '/statistics', lazy: page(() => import('./pages/statistics/StatisticsPage'), 'StatisticsPage') },
              { path: '/statistics/records', lazy: page(() => import('./pages/statistics/RecordsPage'), 'RecordsPage') },
              { path: '/awards', lazy: page(() => import('./pages/statistics/AwardsPage'), 'AwardsPage') },
              { path: '/profile', lazy: page(() => import('./pages/profile/ProfilePage'), 'ProfilePage') },
              { path: '/profile/settings', lazy: page(() => import('./pages/profile/ProfileSettingsPage'), 'ProfileSettingsPage') },
              { path: '/profile/password', lazy: page(() => import('./pages/profile/ChangePasswordPage'), 'ChangePasswordPage') },
            ],
          },
          { path: '*', element: <NotFoundPage /> },
        ],
      },
    ],
  },
];
