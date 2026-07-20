import React, { useState } from 'react';
import { StyleSheet, Text, View, Pressable, KeyboardAvoidingView, Platform } from 'react-native';
import { useRouter } from 'expo-router';
import { useForm, Controller } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import Animated, { FadeInDown } from 'react-native-reanimated';
import { Screen } from '@/components/layout/Screen';
import { Button } from '@/components/ui/Button';
import { Input } from '@/components/ui/Input';
import { ErrorBanner } from '@/components/ui/ErrorBanner';
import { useTheme } from '@/hooks/useTheme';
import { Colors, Spacing, Typography } from '@/constants/theme';
import { loginSchema, type LoginFormValues } from '@/features/auth/schemas/auth.schemas';
import { useLogin } from '@/features/auth/hooks/useLogin';
import { extractApiError } from '@/services/api.client';

export default function LoginScreen() {
  const router = useRouter();
  const theme = useTheme();
  const loginMutation = useLogin();
  const [showPassword, setShowPassword] = useState(false);

  const { control, handleSubmit, formState: { errors } } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: { email: '', password: '' },
  });

  const onSubmit = (data: LoginFormValues) => {
    loginMutation.mutate(data);
  };

  const errorMessage = loginMutation.isError
    ? extractApiError(loginMutation.error).detail
    : null;

  return (
    <Screen style={styles.container} scrollable contentStyle={styles.content}>
      <KeyboardAvoidingView
        behavior={Platform.OS === 'ios' ? 'padding' : undefined}
        style={styles.kav}
      >
        {/* Header */}
        <Animated.View entering={FadeInDown.delay(50).springify()} style={styles.header}>
          <Pressable onPress={() => router.back()} style={styles.backBtn} hitSlop={12}>
            <Text style={[styles.backIcon, { color: theme.textSecondary }]}>←</Text>
          </Pressable>
          <Text style={[styles.title, { color: theme.textPrimary }]}>Welcome back</Text>
          <Text style={[styles.subtitle, { color: theme.textSecondary }]}>
            Log in to access your tickets and bookings.
          </Text>
        </Animated.View>

        {/* Form */}
        <Animated.View entering={FadeInDown.delay(150).springify()} style={styles.form}>
          {errorMessage && (
            <ErrorBanner
              message={errorMessage}
              onDismiss={() => loginMutation.reset()}
            />
          )}

          <Controller
            control={control}
            name="email"
            render={({ field: { onChange, onBlur, value } }) => (
              <Input
                label="Email address"
                placeholder="you@example.com"
                autoCapitalize="none"
                keyboardType="email-address"
                autoComplete="email"
                value={value}
                onChangeText={onChange}
                onBlur={onBlur}
                error={errors.email?.message}
              />
            )}
          />

          <Controller
            control={control}
            name="password"
            render={({ field: { onChange, onBlur, value } }) => (
              <Input
                label="Password"
                placeholder="Your password"
                secureTextEntry={!showPassword}
                autoComplete="current-password"
                value={value}
                onChangeText={onChange}
                onBlur={onBlur}
                error={errors.password?.message}
                rightIcon={
                  <Text style={{ fontSize: 18, color: theme.textSecondary }}>
                    {showPassword ? '🙈' : '👁'}
                  </Text>
                }
                onRightIconPress={() => setShowPassword((v) => !v)}
              />
            )}
          />

          <Pressable onPress={() => router.push('/(auth)/forgot-password')} style={styles.forgotLink}>
            <Text style={[styles.forgotText, { color: theme.primary }]}>Forgot password?</Text>
          </Pressable>

          <Button
            label="Log In"
            onPress={handleSubmit(onSubmit)}
            isLoading={loginMutation.isPending}
            fullWidth
            size="lg"
            style={styles.submitBtn}
          />
        </Animated.View>

        {/* Footer */}
        <Animated.View entering={FadeInDown.delay(250).springify()} style={styles.footer}>
          <Text style={{ color: theme.textSecondary, fontFamily: Typography.fontFamily.regular }}>
            Don't have an account?{' '}
          </Text>
          <Pressable onPress={() => router.push('/(auth)/register')}>
            <Text style={[styles.footerLink, { color: theme.primary }]}>Sign Up</Text>
          </Pressable>
        </Animated.View>
      </KeyboardAvoidingView>
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  kav: { flex: 1 },
  content: { padding: Spacing.xl, justifyContent: 'center', flexGrow: 1 },
  header: { marginBottom: Spacing['2xl'] },
  backBtn: { marginBottom: Spacing.lg },
  backIcon: { fontSize: 22, fontFamily: Typography.fontFamily.regular },
  title: {
    fontFamily: Typography.fontFamily.bold,
    fontSize: Typography.size['2xl'],
    marginBottom: Spacing.sm,
  },
  subtitle: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.base,
    lineHeight: 22,
  },
  form: { gap: Spacing.lg },
  forgotLink: { alignSelf: 'flex-end', marginTop: -Spacing.sm },
  forgotText: {
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.sm,
  },
  submitBtn: { marginTop: Spacing.sm },
  footer: {
    flexDirection: 'row',
    justifyContent: 'center',
    marginTop: Spacing['2xl'],
  },
  footerLink: {
    fontFamily: Typography.fontFamily.semiBold,
    fontSize: Typography.size.base,
  },
});
