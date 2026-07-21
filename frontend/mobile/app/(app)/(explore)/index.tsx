import React from 'react';
import {
  StyleSheet,
  View,
  Text,
  ScrollView,
} from 'react-native';
import Animated, { FadeInDown } from 'react-native-reanimated';
import { Screen } from '@/components/layout/Screen';
import { Spinner } from '@/components/ui/Spinner';
import { ErrorBanner } from '@/components/ui/ErrorBanner';
import { Button } from '@/components/ui/Button';
import { useTheme } from '@/hooks/useTheme';
import { Colors, Radius, Shadows, Spacing, Typography } from '@/constants/theme';
import { useMe } from '@/features/auth/hooks/useMe';
import { useLogout } from '@/features/auth/hooks/useLogout';

import { useRouter } from 'expo-router';
import { FAB } from '@/components/ui/FAB';
// ── Stat card ─────────────────────────────────────────────────────────────────
function StatCard({ emoji, label, value }: { emoji: string; label: string; value: string }) {
  const theme = useTheme();
  return (
    <View style={[styles.statCard, { backgroundColor: theme.card, ...Shadows.sm }]}>
      <Text style={styles.statEmoji}>{emoji}</Text>
      <Text style={[styles.statValue, { color: theme.textPrimary }]}>{value}</Text>
      <Text style={[styles.statLabel, { color: theme.textSecondary }]}>{label}</Text>
    </View>
  );
}

// ── Info row ──────────────────────────────────────────────────────────────────
function InfoRow({ label, value }: { label: string; value: string }) {
  const theme = useTheme();
  return (
    <View style={[styles.infoRow, { borderBottomColor: theme.border }]}>
      <Text style={[styles.infoLabel, { color: theme.textSecondary }]}>{label}</Text>
      <Text style={[styles.infoValue, { color: theme.textPrimary }]}>{value}</Text>
    </View>
  );
}

export default function HomeScreen() {
  const theme = useTheme();
  const { data: user, isLoading, isError, error, refetch } = useMe();
  const router = useRouter();
  const logoutMutation = useLogout();

  if (isLoading) return <Spinner fullScreen />;

  if (isError) {
    return (
      <Screen style={styles.container} contentStyle={styles.centered}>
        <ErrorBanner
          message="Unable to load your profile. Tap to retry."
          onDismiss={() => refetch()}
        />
        <Button
          label="Retry"
          onPress={() => refetch()}
          style={{ marginTop: Spacing.md }}
        />
      </Screen>
    );
  }

  const fullName = `${user?.firstName ?? ''} ${user?.lastName ?? ''}`.trim();
  const initials = `${user?.firstName?.charAt(0) ?? ''}${user?.lastName?.charAt(0) ?? ''}`.toUpperCase();

  const roleColors: Record<string, string> = {
    Admin:     Colors.error[500],
    Organizer: Colors.accent[500],
    Customer:  Colors.primary[500],
  };
  const roleColor = roleColors[user?.role ?? 'Customer'] ?? Colors.primary[500];

  return (
    <Screen style={styles.container} scrollable>
      {/* ── Hero / Avatar section ── */}
      <Animated.View entering={FadeInDown.delay(50).springify()}>
        <View style={[styles.hero, { backgroundColor: theme.surface }]}>
          {/* Background gradient strip */}
          <View style={[styles.heroBanner, { backgroundColor: theme.primary }]} />

          {/* Avatar circle */}
          <View style={[styles.avatarContainer, { borderColor: theme.background }]}>
            <View style={[styles.avatar, { backgroundColor: theme.primary }]}>
              <Text style={styles.avatarText}>{initials || '?'}</Text>
            </View>
          </View>

          <View style={styles.heroContent}>
            <Text style={[styles.heroName, { color: theme.textPrimary }]}>{fullName}</Text>
            <Text style={[styles.heroEmail, { color: theme.textSecondary }]}>{user?.email}</Text>

            {/* Role badge */}
            <View style={[styles.roleBadge, { backgroundColor: roleColor + '18', borderColor: roleColor + '40' }]}>
              <View style={[styles.roleDot, { backgroundColor: roleColor }]} />
              <Text style={[styles.roleText, { color: roleColor }]}>{user?.role}</Text>
            </View>
          </View>
        </View>
      </Animated.View>

      {/* ── Stats Row ── */}
      <Animated.View entering={FadeInDown.delay(150).springify()} style={styles.statsRow}>
        <StatCard
          emoji="✅"
          label="Email Verified"
          value={user?.isEmailVerified ? 'Yes' : 'No'}
        />
        <StatCard emoji="🎟️" label="Tickets" value="0" />
        <StatCard emoji="⭐" label="Events" value="0" />
      </Animated.View>

      {/* ── Account Info Card ── */}
      <Animated.View entering={FadeInDown.delay(200).springify()}>
        <View style={[styles.card, { backgroundColor: theme.card, ...Shadows.sm }]}>
          <Text style={[styles.cardTitle, { color: theme.textPrimary }]}>Account Information</Text>

          <InfoRow label="First Name" value={user?.firstName ?? '—'} />
          <InfoRow label="Last Name"  value={user?.lastName  ?? '—'} />
          <InfoRow label="Email"      value={user?.email     ?? '—'} />
          <InfoRow label="Role"       value={user?.role      ?? '—'} />
          <InfoRow
            label="Email Verified"
            value={user?.isEmailVerified ? '✅ Verified' : '⚠️ Not verified'}
          />
        </View>
      </Animated.View>

      {/* ── Sprint 1 badge ── */}
      <Animated.View entering={FadeInDown.delay(250).springify()}>
        <View style={[styles.card, styles.sprintCard, { backgroundColor: Colors.primary[500] + '12', borderColor: Colors.primary[500] + '30' }]}>
          <Text style={[styles.sprintTitle, { color: Colors.primary[500] }]}>🚀 Sprint 1 Complete</Text>
          <Text style={[styles.sprintSub, { color: theme.textSecondary }]}>
            Register · Login · JWT Auth · /me · Refresh tokens all working.
          </Text>
        </View>
      </Animated.View>

      {/* ── Logout ── */}
      <Animated.View entering={FadeInDown.delay(300).springify()} style={styles.logoutSection}>
        <Button
          label={logoutMutation.isPending ? 'Signing out…' : 'Sign Out'}
          variant="danger"
          fullWidth
          size="lg"
          isLoading={logoutMutation.isPending}
          onPress={() => logoutMutation.mutate()}
        />
      </Animated.View>

      {/* ── Organizer / Admin FAB ── */}
      {(user?.role === 'Organizer' || user?.role === 'Admin') && (
        <FAB
          icon="+"
          onPress={() => router.push('/(app)/create-event')}
        />
      )}
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  centered: { alignItems: 'center', justifyContent: 'center', padding: Spacing.xl },

  // Hero
  hero: {
    marginHorizontal: Spacing.md,
    marginTop: Spacing.md,
    borderRadius: Radius.lg,
    overflow: 'hidden',
    paddingBottom: Spacing.xl,
    ...Shadows.md,
  },
  heroBanner: {
    height: 100,
    opacity: 0.9,
  },
  avatarContainer: {
    position: 'absolute',
    top: 60,
    left: Spacing.xl,
    borderRadius: 44,
    borderWidth: 4,
    padding: 2,
  },
  avatar: {
    width: 80,
    height: 80,
    borderRadius: 40,
    alignItems: 'center',
    justifyContent: 'center',
  },
  avatarText: {
    fontFamily: Typography.fontFamily.bold,
    fontSize: Typography.size.xl,
    color: '#fff',
  },
  heroContent: {
    marginTop: Spacing.xl,
    paddingHorizontal: Spacing.xl,
    alignItems: 'flex-start',
  },
  heroName: {
    fontFamily: Typography.fontFamily.bold,
    fontSize: Typography.size.xl,
    marginBottom: 2,
  },
  heroEmail: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.sm,
    marginBottom: Spacing.sm,
  },
  roleBadge: {
    flexDirection: 'row',
    alignItems: 'center',
    borderRadius: Radius.full,
    borderWidth: 1,
    paddingHorizontal: Spacing.md,
    paddingVertical: 4,
    gap: 6,
  },
  roleDot: { width: 8, height: 8, borderRadius: 4 },
  roleText: {
    fontFamily: Typography.fontFamily.semiBold,
    fontSize: Typography.size.sm,
  },

  // Stats
  statsRow: {
    flexDirection: 'row',
    paddingHorizontal: Spacing.md,
    gap: Spacing.sm,
    marginTop: Spacing['2xl'],
    marginBottom: Spacing.sm,
  },
  statCard: {
    flex: 1,
    borderRadius: Radius.md,
    padding: Spacing.md,
    alignItems: 'center',
    gap: 4,
  },
  statEmoji: { fontSize: 22 },
  statValue: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.base },
  statLabel: { fontFamily: Typography.fontFamily.regular, fontSize: Typography.size.xs, textAlign: 'center' },

  // Card
  card: {
    marginHorizontal: Spacing.md,
    marginTop: Spacing.md,
    borderRadius: Radius.lg,
    padding: Spacing.lg,
  },
  cardTitle: {
    fontFamily: Typography.fontFamily.semiBold,
    fontSize: Typography.size.base,
    marginBottom: Spacing.md,
  },

  // Info rows
  infoRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    paddingVertical: Spacing.sm,
    borderBottomWidth: StyleSheet.hairlineWidth,
  },
  infoLabel: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.sm,
  },
  infoValue: {
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.sm,
    maxWidth: '60%',
    textAlign: 'right',
  },

  // Sprint badge
  sprintCard: {
    borderWidth: 1,
    gap: Spacing.xs,
  },
  sprintTitle: {
    fontFamily: Typography.fontFamily.semiBold,
    fontSize: Typography.size.base,
  },
  sprintSub: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.sm,
    lineHeight: 20,
  },

  // Logout
  logoutSection: {
    marginHorizontal: Spacing.md,
    marginTop: Spacing.xl,
    marginBottom: Spacing['3xl'],
  },
});
