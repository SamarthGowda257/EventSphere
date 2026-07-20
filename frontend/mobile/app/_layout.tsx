import React, { useEffect } from 'react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { Stack, useRouter, useSegments } from 'expo-router';
import * as SplashScreen from 'expo-splash-screen';
import { StatusBar } from 'expo-status-bar';
import { GestureHandlerRootView } from 'react-native-gesture-handler';
import { StyleSheet, View, Text } from 'react-native';
import { useAuthStore } from '@/store/auth.store';
import { useTheme } from '@/hooks/useTheme';
import { Spinner } from '@/components/ui/Spinner';
import { Typography, Colors } from '@/constants/theme';

// Prevent the splash screen from auto-hiding while we hydrate auth state
SplashScreen.preventAutoHideAsync();

const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      retry: 1,
      staleTime: 60 * 1000,
    },
  },
});

// ── Auth Guard ────────────────────────────────────────────────────────────────
// Observes auth state and redirects to the correct section of the app.
function AuthGuard({ children }: { children: React.ReactNode }) {
  const { isAuthenticated, isInitializing, initializeAuth } = useAuthStore();
  const segments = useSegments();
  const router   = useRouter();
  const theme    = useTheme();

  // Step 1: Initialize auth state on first mount
  useEffect(() => {
    initializeAuth();
  }, []);

  // Step 2: Hide native splash screen once our JS takes over
  useEffect(() => {
    // Hide native splash once the initial JS paint is ready
    SplashScreen.hideAsync();
  }, []);

  // Step 3: Watch for auth state changes and redirect
  useEffect(() => {
    if (isInitializing) return; // Wait until initialization is complete

    const inAuthGroup = segments[0] === '(auth)';

    if (!isAuthenticated && !inAuthGroup) {
      // Logged out → send to the welcome/onboarding screen
      router.replace('/(auth)/onboarding');
    } else if (isAuthenticated && inAuthGroup) {
      // Logged in → send to the main app
      router.replace('/(app)/(explore)');
    }
  }, [isAuthenticated, isInitializing, segments]);

  if (isInitializing) {
    return (
      <View style={[styles.splashContainer, { backgroundColor: '#070d1a' }]}>
        <Spinner size="large" color={Colors.primary[500]} />
        <Text style={styles.splashText}>Checking Session...</Text>
      </View>
    );
  }

  return <>{children}</>;
}

const styles = StyleSheet.create({
  splashContainer: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
    gap: 16,
  },
  splashText: {
    color: '#f1f5f9',
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.base,
  },
});

// ── Root Layout ────────────────────────────────────────────────────────────────
export default function RootLayout() {
  const theme = useTheme();

  return (
    <GestureHandlerRootView style={{ flex: 1 }}>
      <QueryClientProvider client={queryClient}>
        <AuthGuard>
          <StatusBar style={theme.statusBar} />
          <Stack screenOptions={{ headerShown: false }} />
        </AuthGuard>
      </QueryClientProvider>
    </GestureHandlerRootView>
  );
}
