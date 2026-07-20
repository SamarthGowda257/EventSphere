import React from 'react';
import { StyleSheet, View, Text } from 'react-native';
import { useRouter } from 'expo-router';
import { Screen } from '@/components/layout/Screen';
import { Button } from '@/components/ui/Button';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography } from '@/constants/theme';

export default function SeatSelectionScreen() {
  const router = useRouter();
  const theme = useTheme();

  return (
    <Screen style={styles.container}>
      <View style={styles.header}>
        <Text style={[styles.title, { color: theme.textPrimary }]}>Select Seats</Text>
        <Text style={[styles.subtitle, { color: theme.textSecondary }]}>Choose your preferred seats for the event.</Text>
      </View>

      <View style={styles.mapPlaceholder}>
        <Text style={{ fontSize: 50, marginBottom: Spacing.md }}>💺</Text>
        <Text style={{ color: theme.textSecondary, fontFamily: Typography.fontFamily.medium }}>Interactive Seat Map Placeholder</Text>
      </View>

      <View style={[styles.footer, { backgroundColor: theme.surfaceVariant }]}>
        <View style={styles.summary}>
          <Text style={[styles.summaryText, { color: theme.textPrimary }]}>2 Seats Selected</Text>
          <Text style={[styles.totalText, { color: theme.primary }]}>$120.00</Text>
        </View>
        <Button
          label="Continue to Checkout"
          fullWidth
          onPress={() => router.push('/(app)/checkout')}
        />
      </View>
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, justifyContent: 'space-between' },
  header: { padding: Spacing.xl, paddingBottom: 0 },
  title: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.xl },
  subtitle: { fontFamily: Typography.fontFamily.regular, fontSize: Typography.size.sm, marginTop: 4 },
  mapPlaceholder: { flex: 1, alignItems: 'center', justifyContent: 'center' },
  footer: { padding: Spacing.xl, paddingBottom: Spacing['3xl'], borderTopLeftRadius: 24, borderTopRightRadius: 24 },
  summary: { flexDirection: 'row', justifyContent: 'space-between', marginBottom: Spacing.lg },
  summaryText: { fontFamily: Typography.fontFamily.semiBold, fontSize: Typography.size.base },
  totalText: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.lg },
});
