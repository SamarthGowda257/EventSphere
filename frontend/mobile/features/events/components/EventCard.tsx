import React from 'react';
import {
  Image,
  Pressable,
  StyleSheet,
  Text,
  View,
} from 'react-native';
import Animated, {
  useAnimatedStyle,
  useSharedValue,
  withSpring,
} from 'react-native-reanimated';
import { useRouter } from 'expo-router';
import { useTheme } from '@/hooks/useTheme';
import { Radius, Shadows, Spacing, Typography } from '@/constants/theme';
import { formatShortDate, formatCurrency } from '@/utils/format.utils';
import { Badge } from '@/components/ui/Badge';
import type { EventSummary } from '@/types/event.types';



interface EventCardProps {
  event: EventSummary;
  width?: number;
}

const AnimatedPressable = Animated.createAnimatedComponent(Pressable);

export function EventCard({ event, width = 200 }: EventCardProps) {
  const theme = useTheme();
  const router = useRouter();
  const scale = useSharedValue(1);

  const animStyle = useAnimatedStyle(() => ({
    transform: [{ scale: scale.value }],
  }));

  const handlePress = () => {
    router.push(`/(app)/(explore)/${event.id}`);
  };

  const isSoldOut = event.remainingSeats === 0;
  const isFree    = event.price === 0;

  return (
    <AnimatedPressable
      style={[animStyle, styles.card, { width, backgroundColor: theme.card }, Shadows.md]}
      onPressIn={() => { scale.value = withSpring(0.97, { damping: 15 }); }}
      onPressOut={() => { scale.value = withSpring(1, { damping: 15 }); }}
      onPress={handlePress}
    >
      {/* Poster */}
      <View style={styles.imageContainer}>
        {event.imageUrl ? (
          <Image source={{ uri: event.imageUrl }} style={styles.image} />
        ) : (
          <View style={[styles.image, { backgroundColor: theme.surfaceVariant }]} />
        )}
        
        {/* Category badge */}
        <View style={[styles.categoryPill, { backgroundColor: event.categoryColor || 'rgba(0,0,0,0.55)' }]}>
          <Text style={styles.emoji}>{event.categoryIcon || '🎉'}</Text>
        </View>

        {event.isFeatured ? (
          <View style={[styles.trendingBadge, { backgroundColor: theme.accent }]}>
            <Text style={styles.trendingText}>🔥 Featured</Text>
          </View>
        ) : null}
      </View>

      {/* Info */}
      <View style={[styles.info, { padding: Spacing.sm }]}>
        <Text style={[styles.title, { color: theme.textPrimary }]} numberOfLines={2}>
          {event.title}
        </Text>

        <Text style={[styles.venue, { color: theme.textSecondary }]} numberOfLines={1}>
          📍 {event.city}
        </Text>

        <View style={styles.footer}>
          <Text style={[styles.date, { color: theme.textSecondary }]}>
            {formatShortDate(event.startTime)}
          </Text>
          <Text style={[styles.price, { color: isSoldOut ? theme.error : theme.primary }]}>
            {isSoldOut
              ? 'Sold Out'
              : isFree
              ? 'Free'
              : `From ${formatCurrency(event.price, 'USD')}`}
          </Text>
        </View>
      </View>
    </AnimatedPressable>
  );
}

const styles = StyleSheet.create({
  card: {
    borderRadius: Radius.lg,
    overflow: 'hidden',
  },
  imageContainer: {
    height: 140,
    position: 'relative',
  },
  image: {
    width: '100%',
    height: '100%',
    resizeMode: 'cover',
  },

  categoryPill: {
    position: 'absolute',
    top: 8,
    left: 8,
    backgroundColor: 'rgba(0,0,0,0.55)',
    borderRadius: Radius.full,
    width: 32,
    height: 32,
    alignItems: 'center',
    justifyContent: 'center',
  },
  emoji: { fontSize: 16 },
  trendingBadge: {
    position: 'absolute',
    top: 8,
    right: 8,
    paddingHorizontal: 8,
    paddingVertical: 3,
    borderRadius: Radius.full,
  },
  trendingText: {
    color: '#fff',
    fontSize: Typography.size.xs,
    fontFamily: Typography.fontFamily.semiBold,
  },
  info: {
    gap: 4,
  },
  title: {
    fontFamily: Typography.fontFamily.semiBold,
    fontSize: Typography.size.sm,
    lineHeight: 18,
  },
  venue: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.xs,
  },
  footer: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginTop: 4,
  },
  date: {
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.xs,
  },
  price: {
    fontFamily: Typography.fontFamily.bold,
    fontSize: Typography.size.xs,
  },
});
