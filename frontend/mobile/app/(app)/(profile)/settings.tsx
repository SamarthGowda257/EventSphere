import React from 'react';
import { StyleSheet, View, Text, Switch } from 'react-native';
import { Screen } from '@/components/layout/Screen';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography, Radius } from '@/constants/theme';
import { useUIStore } from '@/store/ui.store';

export default function SettingsScreen() {
  const theme = useTheme();
  const { colorScheme, setColorScheme } = useUIStore();

  const toggleTheme = (val: boolean) => {
    setColorScheme(val ? 'dark' : 'light');
  };

  return (
    <Screen style={styles.container}>
      <View style={styles.header}>
        <Text style={[styles.title, { color: theme.textPrimary }]}>Settings</Text>
      </View>

      <View style={[styles.section, { backgroundColor: theme.surfaceVariant }]}>
        <View style={styles.row}>
          <Text style={[styles.label, { color: theme.textPrimary }]}>Dark Mode</Text>
          <Switch
            value={colorScheme === 'dark'}
            onValueChange={toggleTheme}
            trackColor={{ false: theme.border, true: theme.primary }}
          />
        </View>
      </View>
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  header: { padding: Spacing.md, paddingBottom: Spacing.sm },
  title: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.xl },
  section: {
    margin: Spacing.md,
    borderRadius: Radius.lg,
    padding: Spacing.md,
  },
  row: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
  },
  label: { fontFamily: Typography.fontFamily.medium, fontSize: Typography.size.base },
});
