import React from 'react';
import { Pressable, StyleSheet, Text } from 'react-native';
import { useTheme } from '@/hooks/useTheme';
import { Radius, Spacing, Typography } from '@/constants/theme';


interface CategoryChipProps {
  category: { id: string; name: string; icon: string; color: string };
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
      <Text style={styles.emoji}>{category.icon}</Text>
      <Text
        style={[
          styles.label,
          { color: isSelected ? '#fff' : theme.textSecondary },
        ]}
      >
        {category.name}
      </Text>
    </Pressable>
  );
}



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
