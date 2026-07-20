import React from 'react';
import { FlatList, StyleSheet, Text, View } from 'react-native';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography } from '@/constants/theme';
import { EventCard } from './EventCard';
import type { EventSummary } from '@/types/event.types';

interface EventCarouselProps {
  title: string;
  subtitle?: string;
  events: EventSummary[];
  cardWidth?: number;
}

export function EventCarousel({
  title,
  subtitle,
  events,
  cardWidth = 200,
}: EventCarouselProps) {
  const theme = useTheme();

  return (
    <View style={styles.container}>
      {/* Header */}
      <View style={[styles.header, { paddingHorizontal: Spacing.md }]}>
        <View>
          <Text style={[styles.title, { color: theme.textPrimary }]}>{title}</Text>
          {subtitle ? (
            <Text style={[styles.subtitle, { color: theme.textSecondary }]}>{subtitle}</Text>
          ) : null}
        </View>
        <Text style={[styles.seeAll, { color: theme.primary }]}>See all</Text>
      </View>

      {/* Horizontal list */}
      <FlatList
        data={events}
        keyExtractor={(item) => item.id}
        horizontal
        showsHorizontalScrollIndicator={false}
        contentContainerStyle={styles.list}
        ItemSeparatorComponent={() => <View style={{ width: Spacing.sm }} />}
        renderItem={({ item }) => <EventCard event={item} width={cardWidth} />}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { gap: Spacing.sm },
  header: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'flex-end',
  },
  title: {
    fontFamily: Typography.fontFamily.bold,
    fontSize: Typography.size.lg,
  },
  subtitle: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.sm,
    marginTop: 2,
  },
  seeAll: {
    fontFamily: Typography.fontFamily.semiBold,
    fontSize: Typography.size.sm,
  },
  list: {
    paddingHorizontal: Spacing.md,
    paddingBottom: 4,
  },
});
