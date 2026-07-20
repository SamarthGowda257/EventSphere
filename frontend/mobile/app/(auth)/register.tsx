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
import { Spacing, Typography } from '@/constants/theme';
import { registerSchema, type RegisterFormValues } from '@/features/auth/schemas/auth.schemas';
import { useRegister } from '@/features/auth/hooks/useRegister';
import { extractApiError } from '@/services/api.client';

export default function RegisterScreen() {
  const router = useRouter();
  const theme = useTheme();
  const registerMutation = useRegister();
  const [showPassword, setShowPassword] = useState(false);
  const [showConfirm, setShowConfirm] = useState(false);

  const { control, handleSubmit, formState: { errors } } = useForm<RegisterFormValues>({
    resolver: zodResolver(registerSchema),
    defaultValues: { firstName: '', lastName: '', email: '', password: '', confirmPassword: '' },
  });

  const onSubmit = (data: RegisterFormValues) => {
    registerMutation.mutate({
      firstName: data.firstName,
      lastName:  data.lastName,
      email:     data.email,
      password:  data.password,
      role:      'Customer',
    });
  };

  const errorMessage = registerMutation.isError
    ? extractApiError(registerMutation.error).detail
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
          <Text style={[styles.title, { color: theme.textPrimary }]}>Create Account</Text>
          <Text style={[styles.subtitle, { color: theme.textSecondary }]}>
            Join EventSphere and start discovering amazing events.
          </Text>
        </Animated.View>

        {/* Form */}
        <Animated.View entering={FadeInDown.delay(150).springify()} style={styles.form}>
          {errorMessage && (
            <ErrorBanner
              message={errorMessage}
              onDismiss={() => registerMutation.reset()}
            />
          )}

          <View style={styles.row}>
            <Controller
              control={control}
              name="firstName"
              render={({ field: { onChange, onBlur, value } }) => (
                <Input
                  label="First Name"
                  placeholder="John"
                  value={value}
                  onChangeText={onChange}
                  onBlur={onBlur}
                  error={errors.firstName?.message}
                  containerStyle={{ flex: 1 }}
                />
              )}
            />
            <Controller
              control={control}
              name="lastName"
              render={({ field: { onChange, onBlur, value } }) => (
                <Input
                  label="Last Name"
                  placeholder="Doe"
                  value={value}
                  onChangeText={onChange}
                  onBlur={onBlur}
                  error={errors.lastName?.message}
                  containerStyle={{ flex: 1 }}
                />
              )}
            />
          </View>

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
                placeholder="Create a strong password"
                secureTextEntry={!showPassword}
                autoComplete="new-password"
                value={value}
                onChangeText={onChange}
                onBlur={onBlur}
                error={errors.password?.message}
                hint="Min 8 chars, one uppercase, one number"
                rightIcon={
                  <Text style={{ fontSize: 18, color: theme.textSecondary }}>
                    {showPassword ? '🙈' : '👁'}
                  </Text>
                }
                onRightIconPress={() => setShowPassword((v) => !v)}
              />
            )}
          />

          <Controller
            control={control}
            name="confirmPassword"
            render={({ field: { onChange, onBlur, value } }) => (
              <Input
                label="Confirm Password"
                placeholder="Repeat your password"
                secureTextEntry={!showConfirm}
                autoComplete="new-password"
                value={value}
                onChangeText={onChange}
                onBlur={onBlur}
                error={errors.confirmPassword?.message}
                rightIcon={
                  <Text style={{ fontSize: 18, color: theme.textSecondary }}>
                    {showConfirm ? '🙈' : '👁'}
                  </Text>
                }
                onRightIconPress={() => setShowConfirm((v) => !v)}
              />
            )}
          />

          <Button
            label="Create Account"
            onPress={handleSubmit(onSubmit)}
            isLoading={registerMutation.isPending}
            fullWidth
            size="lg"
            style={styles.submitBtn}
          />
        </Animated.View>

        {/* Footer */}
        <Animated.View entering={FadeInDown.delay(250).springify()} style={styles.footer}>
          <Text style={{ color: theme.textSecondary, fontFamily: Typography.fontFamily.regular }}>
            Already have an account?{' '}
          </Text>
          <Pressable onPress={() => router.push('/(auth)/login')}>
            <Text style={[styles.footerLink, { color: theme.primary }]}>Log In</Text>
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
  row: { flexDirection: 'row', gap: Spacing.md },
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
