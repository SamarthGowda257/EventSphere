import React from 'react';
import { View, Text, StyleSheet, type ViewStyle } from 'react-native';
import { useTheme } from '@/hooks/useTheme';
import { Radius, Spacing, Typography } from '@/constants/theme';

type BadgeVariant = 'primary' | 'success' | 'warning' | 'error' | 'neutral';

interface BadgeProps {
  label: string;
  variant?: BadgeVariant;
  style?: ViewStyle;
  dot?: boolean;
}

export function Badge({ label, variant = 'primary', style, dot = false }: BadgeProps) {
  const theme = useTheme();

  const colors: Record<BadgeVariant, { bg: string; text: string }> = {
    primary: { bg: theme.primaryLight, text: theme.primary },
    success: { bg: theme.success + '22', text: theme.success },
    warning: { bg: theme.warning + '22', text: theme.warning },
    error:   { bg: theme.error   + '22', text: theme.error },
    neutral: { bg: theme.surfaceVariant, text: theme.textSecondary },
  };

  const { bg, text } = colors[variant];

  return (
    <View style={[styles.badge, { backgroundColor: bg }, style]}>
      {dot ? (
        <View style={[styles.dot, { backgroundColor: text }]} />
      ) : null}
      <Text style={[styles.label, { color: text }]}>{label}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  badge: {
    flexDirection: 'row',
    alignItems: 'center',
    alignSelf: 'flex-start',
    paddingHorizontal: Spacing.sm,
    paddingVertical: 3,
    borderRadius: Radius.full,
    gap: 4,
  },
  dot: {
    width: 6,
    height: 6,
    borderRadius: 3,
  },
  label: {
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.xs,
    letterSpacing: 0.3,
  },
});
