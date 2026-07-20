import React from 'react';
import { StyleSheet, View, Text } from 'react-native';
import { useRouter } from 'expo-router';
import { Screen } from '@/components/layout/Screen';
import { Button } from '@/components/ui/Button';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography, Radius } from '@/constants/theme';
import { Input } from '@/components/ui/Input';

export default function CheckoutScreen() {
  const router = useRouter();
  const theme = useTheme();

  return (
    <Screen style={styles.container} scrollable>
      <View style={styles.header}>
        <Text style={[styles.title, { color: theme.textPrimary }]}>Checkout</Text>
      </View>

      <View style={[styles.section, { backgroundColor: theme.surfaceVariant }]}>
        <Text style={[styles.sectionTitle, { color: theme.textPrimary }]}>Order Summary</Text>
        <View style={styles.row}>
          <Text style={{ color: theme.textSecondary }}>2x General Admission</Text>
          <Text style={{ color: theme.textPrimary, fontFamily: Typography.fontFamily.semiBold }}>$100.00</Text>
        </View>
        <View style={styles.row}>
          <Text style={{ color: theme.textSecondary }}>Service Fee</Text>
          <Text style={{ color: theme.textPrimary, fontFamily: Typography.fontFamily.semiBold }}>$20.00</Text>
        </View>
        <View style={[styles.divider, { backgroundColor: theme.border }]} />
        <View style={styles.row}>
          <Text style={{ color: theme.textPrimary, fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.lg }}>Total</Text>
          <Text style={{ color: theme.primary, fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.lg }}>$120.00</Text>
        </View>
      </View>

      <View style={[styles.section, { backgroundColor: theme.surfaceVariant }]}>
        <Input placeholder="Enter Promo Code" containerStyle={{ marginBottom: Spacing.sm }} />
        <Button label="Apply" variant="secondary" />
      </View>

      <View style={styles.footer}>
        <Button
          label="Pay $120.00"
          fullWidth
          onPress={() => router.push('/(app)/booking-success')}
        />
      </View>
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  header: { padding: Spacing.xl, paddingBottom: Spacing.md },
  title: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.xl },
  section: { padding: Spacing.lg, marginHorizontal: Spacing.md, marginBottom: Spacing.md, borderRadius: Radius.lg },
  sectionTitle: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.md, marginBottom: Spacing.md },
  row: { flexDirection: 'row', justifyContent: 'space-between', marginBottom: Spacing.sm },
  divider: { height: 1, marginVertical: Spacing.md },
  footer: { padding: Spacing.xl, marginTop: 'auto' }
});
