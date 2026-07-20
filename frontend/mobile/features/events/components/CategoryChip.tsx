import React from 'react';
import { Pressable, StyleSheet, Text } from 'react-native';
import { useTheme } from '@/hooks/useTheme';
import { Radius, Spacing, Typography } from '@/constants/theme';
import type { EventCategory } from '@/types/event.types';

const CATEGORIES: { id: EventCategory | 'all'; label: string; emoji: string }[] = [
  { id: 'all',     label: 'All',      emoji: '✨' },
  { id: 'music',   label: 'Music',    emoji: '🎵' },
  { id: 'sports',  label: 'Sports',   emoji: '⚽' },
  { id: 'comedy',  label: 'Comedy',   emoji: '😂' },
  { id: 'tech',    label: 'Tech',     emoji: '💻' },
  { id: 'theatre', label: 'Theatre',  emoji: '🎭' },
  { id: 'arts',    label: 'Arts',     emoji: '🎨' },
  { id: 'food',    label: 'Food',     emoji: '🍽️' },
  { id: 'outdoor', label: 'Outdoor',  emoji: '🏕️' },
];

interface CategoryChipProps {
  category: (typeof CATEGORIES)[number];
  isSelected: boolean;
  onPress: () => void;
}

export function CategoryChip({ category, isSelected, onPress }: CategoryChipProps) {
  const theme = useTheme();

  return (
    <Pressable
      style={[
        styles.chip,
        {
          backgroundColor: isSelected ? theme.primary : theme.surfaceVariant,
          borderColor: isSelected ? theme.primary : theme.border,
        },
      ]}
      onPress={onPress}
    >
      <Text style={styles.emoji}>{category.emoji}</Text>
      <Text
        style={[
          styles.label,
          { color: isSelected ? '#fff' : theme.textSecondary },
        ]}
      >
        {category.label}
      </Text>
    </Pressable>
  );
}

export { CATEGORIES };

const styles = StyleSheet.create({
  chip: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 5,
    paddingHorizontal: Spacing.md,
    paddingVertical: Spacing.xs + 2,
    borderRadius: Radius.full,
    borderWidth: 1,
  },
  emoji: { fontSize: 14 },
  label: {
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.sm,
  },
});
