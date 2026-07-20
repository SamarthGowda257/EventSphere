import React from 'react';
import { StyleSheet, View, Text } from 'react-native';
import { useRouter } from 'expo-router';
import { Screen } from '@/components/layout/Screen';
import { Button } from '@/components/ui/Button';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography, Radius } from '@/constants/theme';

export default function BookingSuccessScreen() {
  const router = useRouter();
  const theme = useTheme();

  return (
    <Screen style={styles.container}>
      <View style={styles.content}>
        <View style={styles.successIcon}>
          <Text style={{ fontSize: 80 }}>🎉</Text>
        </View>
        <Text style={[styles.title, { color: theme.textPrimary }]}>Booking Confirmed!</Text>
        <Text style={[styles.subtitle, { color: theme.textSecondary }]}>
          Your tickets have been successfully booked. An email confirmation has been sent to your registered email address.
        </Text>

        <View style={[styles.qrPlaceholder, { backgroundColor: theme.surfaceVariant }]}>
          <Text style={{ fontSize: 60, marginBottom: Spacing.sm }}>QR</Text>
          <Text style={{ color: theme.textSecondary, fontFamily: Typography.fontFamily.medium }}>Scan at the venue</Text>
        </View>
      </View>

      <View style={styles.footer}>
        <Button
          label="View My Tickets"
          fullWidth
          onPress={() => router.replace('/(app)/(tickets)')}
          style={{ marginBottom: Spacing.md }}
        />
        <Button
          label="Back to Explore"
          variant="secondary"
          fullWidth
          onPress={() => router.replace('/(app)/(explore)')}
        />
      </View>
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  content: { flex: 1, alignItems: 'center', justifyContent: 'center', padding: Spacing.xl },
  successIcon: { marginBottom: Spacing.lg },
  title: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size['2xl'], textAlign: 'center', marginBottom: Spacing.sm },
  subtitle: { fontFamily: Typography.fontFamily.regular, fontSize: Typography.size.md, textAlign: 'center', lineHeight: Typography.lineHeight.relaxed, marginBottom: Spacing.xl },
  qrPlaceholder: { width: 200, height: 200, alignItems: 'center', justifyContent: 'center', borderRadius: Radius.lg },
  footer: { padding: Spacing.xl, paddingBottom: Spacing['3xl'] }
});
