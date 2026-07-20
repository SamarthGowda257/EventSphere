import React, { useState } from 'react';
import { StyleSheet, Text, View, Pressable } from 'react-native';
import { useRouter } from 'expo-router';
import { useForm, Controller } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useMutation } from '@tanstack/react-query';
import { Screen } from '@/components/layout/Screen';
import { Button } from '@/components/ui/Button';
import { Input } from '@/components/ui/Input';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography } from '@/constants/theme';
import { forgotPasswordSchema, type ForgotPasswordValues } from '@/features/auth/schemas/auth.schemas';
import { authService } from '@/services/auth.service';

export default function ForgotPasswordScreen() {
  const router = useRouter();
  const theme = useTheme();
  const [isSubmitted, setIsSubmitted] = useState(false);

  const resetMutation = useMutation({
    mutationFn: (data: ForgotPasswordValues) => authService.forgotPassword(data),
    onSuccess: () => setIsSubmitted(true),
  });

  const { control, handleSubmit, formState: { errors } } = useForm<ForgotPasswordValues>({
    resolver: zodResolver(forgotPasswordSchema),
    defaultValues: { email: '' },
  });

  const onSubmit = (data: ForgotPasswordValues) => {
    resetMutation.mutate(data);
  };

  return (
    <Screen style={styles.container} scrollable contentStyle={styles.content}>
      <View style={styles.header}>
        <Text style={[styles.title, { color: theme.textPrimary }]}>Reset Password</Text>
        <Text style={[styles.subtitle, { color: theme.textSecondary }]}>
          {isSubmitted
            ? "We've sent password reset instructions to your email."
            : "Enter the email associated with your account and we'll send you a link to reset your password."}
        </Text>
      </View>

      {!isSubmitted ? (
        <View style={styles.form}>
          <Controller
            control={control}
            name="email"
            render={({ field: { onChange, onBlur, value } }) => (
              <Input
                label="Email"
                placeholder="Enter your email"
                autoCapitalize="none"
                keyboardType="email-address"
                value={value}
                onChangeText={onChange}
                onBlur={onBlur}
                error={errors.email?.message}
              />
            )}
          />

          <Button
            label="Send Reset Link"
            onPress={handleSubmit(onSubmit)}
            isLoading={resetMutation.isPending}
            fullWidth
            style={styles.submitBtn}
          />

          {resetMutation.isError && (
              <Text style={[styles.serverError, {color: theme.error}]}>Failed to send reset link. Please try again.</Text>
          )}
        </View>
      ) : (
        <Button
          label="Back to Login"
          onPress={() => router.push('/(auth)/login')}
          fullWidth
          style={styles.submitBtn}
        />
      )}

      {!isSubmitted && (
          <View style={styles.footer}>
            <Pressable onPress={() => router.back()}>
                <Text style={[styles.loginLink, { color: theme.primary }]}>Back to Login</Text>
            </Pressable>
          </View>
      )}
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  content: { padding: Spacing.xl, justifyContent: 'center' },
  header: { marginBottom: Spacing['2xl'] },
  title: {
    fontFamily: Typography.fontFamily.bold,
    fontSize: Typography.size['2xl'],
    marginBottom: Spacing.sm,
  },
  subtitle: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.md,
    lineHeight: Typography.lineHeight.relaxed,
  },
  form: { gap: Spacing.lg },
  submitBtn: { marginTop: Spacing.md },
  footer: {
    alignItems: 'center',
    marginTop: Spacing['3xl'],
  },
  loginLink: {
    fontFamily: Typography.fontFamily.semiBold,
  },
  serverError: {
    textAlign: 'center',
    fontFamily: Typography.fontFamily.medium,
    marginTop: Spacing.sm
  }
});
