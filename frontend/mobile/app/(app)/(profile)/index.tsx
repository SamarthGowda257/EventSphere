import React from 'react';
import { StyleSheet, View, Text, Pressable, ActivityIndicator } from 'react-native';
import { useRouter } from 'expo-router';
import { Screen } from '@/components/layout/Screen';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography, Radius } from '@/constants/theme';
import { useAuthStore } from '@/store/auth.store';
import { Avatar } from '@/components/ui/Avatar';
import { Button } from '@/components/ui/Button';
import { useLogout } from '@/features/auth/hooks/useLogout';

export default function ProfileScreen() {
  const theme = useTheme();
  const router = useRouter();
  const user = useAuthStore((s) => s.user);
  const logoutMutation = useLogout();

  return (
    <Screen style={styles.container} scrollable>
      <View style={styles.header}>
        <Text style={[styles.title, { color: theme.textPrimary }]}>Profile</Text>
      </View>

      <View style={[styles.profileCard, { backgroundColor: theme.surfaceVariant }]}>
        <Avatar name={user?.firstName || 'Guest'} size={80} />
        <Text style={[styles.name, { color: theme.textPrimary }]}>
          {user?.firstName} {user?.lastName}
        </Text>
        <Text style={[styles.email, { color: theme.textSecondary }]}>{user?.email}</Text>
        <Text style={[styles.role, { color: theme.primary }]}>{user?.role}</Text>
      </View>

      <View style={styles.menuGroup}>
        <Pressable
          style={[styles.menuItem, { borderBottomColor: theme.border }]}
          onPress={() => router.push('/(app)/(profile)/settings')}
        >
          <Text style={[styles.menuText, { color: theme.textPrimary }]}>⚙️  Settings</Text>
          <Text style={[styles.menuArrow, { color: theme.textSecondary }]}>›</Text>
        </Pressable>
      </View>

      <View style={styles.logoutContainer}>
        <Button
          label={logoutMutation.isPending ? 'Logging out…' : 'Log Out'}
          variant="danger"
          fullWidth
          onPress={() => logoutMutation.mutate()}
          disabled={logoutMutation.isPending}
        />
      </View>
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  header: { padding: Spacing.md, paddingBottom: Spacing.sm },
  title: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.xl },
  profileCard: {
    alignItems: 'center',
    padding: Spacing.xl,
    margin: Spacing.md,
    borderRadius: Radius.lg,
  },
  name: {
    fontFamily: Typography.fontFamily.bold,
    fontSize: Typography.size.lg,
    marginTop: Spacing.md,
  },
  email: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.sm,
    marginTop: 4,
  },
  role: {
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.xs,
    textTransform: 'uppercase',
    marginTop: 4,
    letterSpacing: 1,
  },
  menuGroup: { marginHorizontal: Spacing.md, marginTop: Spacing.lg },
  menuItem: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    paddingVertical: Spacing.lg,
    borderBottomWidth: StyleSheet.hairlineWidth,
  },
  menuText: { fontFamily: Typography.fontFamily.medium, fontSize: Typography.size.base },
  menuArrow: { fontSize: 22 },
  logoutContainer: {
    padding: Spacing.md,
    marginTop: 'auto',
    paddingBottom: Spacing['3xl'],
  },
});
