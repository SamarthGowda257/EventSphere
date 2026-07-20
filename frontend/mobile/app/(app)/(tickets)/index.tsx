import React from 'react';
import { StyleSheet, View, Text } from 'react-native';
import { Screen } from '@/components/layout/Screen';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography } from '@/constants/theme';

export default function TicketsScreen() {
  const theme = useTheme();

  return (
    <Screen style={styles.container}>
      <View style={styles.header}>
        <Text style={[styles.title, { color: theme.textPrimary }]}>My Tickets</Text>
      </View>
      
      <View style={styles.emptyState}>
        <Text style={{ fontSize: 40, marginBottom: Spacing.md }}>🎫</Text>
        <Text style={[styles.emptyText, { color: theme.textSecondary }]}>
          You don't have any upcoming events.
        </Text>
      </View>
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  header: { padding: Spacing.md, paddingBottom: Spacing.sm },
  title: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.xl },
  emptyState: { flex: 1, alignItems: 'center', justifyContent: 'center', padding: Spacing.xl },
  emptyText: { fontFamily: Typography.fontFamily.medium, fontSize: Typography.size.md, textAlign: 'center' },
});
