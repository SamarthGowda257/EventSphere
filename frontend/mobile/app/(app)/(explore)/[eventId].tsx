import React from 'react';
import { StyleSheet, View, Text, Image, ScrollView, ActivityIndicator, Pressable } from 'react-native';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography, Radius } from '@/constants/theme';
import { useEventDetail } from '@/features/events/hooks/useEvents';
import { formatEventDate, formatEventTime, formatCurrency } from '@/utils/format.utils';
import { Button } from '@/components/ui/Button';
import { Badge } from '@/components/ui/Badge';
import { Avatar } from '@/components/ui/Avatar';

export default function EventDetailScreen() {
  const { eventId } = useLocalSearchParams<{ eventId: string }>();
  const router = useRouter();
  const theme = useTheme();
  const insets = useSafeAreaInsets();

  const { data: event, isLoading, isError } = useEventDetail(eventId as string);

  if (isLoading) {
    return (
      <View style={[styles.center, { backgroundColor: theme.background }]}>
        <ActivityIndicator size="large" color={theme.primary} />
      </View>
    );
  }

  if (isError || !event) {
    return (
      <View style={[styles.center, { backgroundColor: theme.background }]}>
        <Text style={{ color: theme.textPrimary }}>Failed to load event details.</Text>
        <Button label="Go Back" onPress={() => router.back()} style={{ marginTop: Spacing.md }} />
      </View>
    );
  }

  const isSoldOut = event.status === 'sold_out';

  return (
    <View style={[styles.container, { backgroundColor: theme.background }]}>
      <ScrollView showsVerticalScrollIndicator={false} contentContainerStyle={{ paddingBottom: 100 }}>
        {/* Hero Image */}
        <View style={styles.imageContainer}>
          <Image source={{ uri: event.bannerUrl ?? event.posterUrl }} style={styles.image} />
          
          {/* Back Button (Absolute) */}
          <Pressable
            style={[styles.backButton, { top: insets.top || Spacing.md }]}
            onPress={() => router.back()}
          >
            <Text style={styles.backIcon}>←</Text>
          </Pressable>
        </View>

        {/* Content */}
        <View style={styles.content}>
          <View style={styles.header}>
            <Text style={[styles.title, { color: theme.textPrimary }]}>{event.title}</Text>
            <View style={styles.badges}>
              <Badge label={event.category.toUpperCase()} variant="primary" />
              {isSoldOut ? <Badge label="SOLD OUT" variant="error" /> : null}
            </View>
          </View>

          {/* Quick Info Grid */}
          <View style={[styles.infoGrid, { backgroundColor: theme.surfaceVariant }]}>
            <View style={styles.infoCol}>
              <Text style={[styles.infoLabel, { color: theme.textSecondary }]}>Date</Text>
              <Text style={[styles.infoVal, { color: theme.textPrimary }]}>{formatEventDate(event.startDate)}</Text>
              <Text style={[styles.infoSub, { color: theme.textSecondary }]}>{formatEventTime(event.startDate)}</Text>
            </View>
            <View style={[styles.divider, { backgroundColor: theme.border }]} />
            <View style={styles.infoCol}>
              <Text style={[styles.infoLabel, { color: theme.textSecondary }]}>Venue</Text>
              <Text style={[styles.infoVal, { color: theme.textPrimary }]} numberOfLines={1}>{event.venue.name}</Text>
              <Text style={[styles.infoSub, { color: theme.textSecondary }]} numberOfLines={1}>{event.venue.city}</Text>
            </View>
          </View>

          {/* Organizer */}
          <View style={styles.section}>
            <Text style={[styles.sectionTitle, { color: theme.textPrimary }]}>Organized by</Text>
            <View style={styles.organizerRow}>
              <Avatar name={event.organizer.name} uri={event.organizer.avatarUrl} size={48} />
              <View style={styles.organizerInfo}>
                <Text style={[styles.organizerName, { color: theme.textPrimary }]}>
                  {event.organizer.name} {event.organizer.isVerified ? '✓' : ''}
                </Text>
                <Text style={[styles.organizerSub, { color: theme.textSecondary }]}>
                  {event.organizer.eventsCount} events
                </Text>
              </View>
            </View>
          </View>

          {/* Description */}
          <View style={styles.section}>
            <Text style={[styles.sectionTitle, { color: theme.textPrimary }]}>About Event</Text>
            <Text style={[styles.description, { color: theme.textSecondary }]}>
              {event.description}
            </Text>
          </View>

          {/* Ticket Types preview */}
          <View style={styles.section}>
            <Text style={[styles.sectionTitle, { color: theme.textPrimary }]}>Tickets</Text>
            {event.ticketTypes.map((tt) => (
              <View key={tt.id} style={[styles.ticketRow, { borderColor: theme.border }]}>
                <View>
                  <Text style={[styles.ticketName, { color: theme.textPrimary }]}>{tt.name}</Text>
                  <Text style={[styles.ticketAvailable, { color: tt.availableSeats < 100 ? theme.warning : theme.textSecondary }]}>
                    {tt.availableSeats} available
                  </Text>
                </View>
                <Text style={[styles.ticketPrice, { color: theme.primary }]}>
                  {formatCurrency(tt.price, tt.currency)}
                </Text>
              </View>
            ))}
          </View>
        </View>
      </ScrollView>

      {/* Fixed Bottom Bar */}
      <View style={[styles.bottomBar, { backgroundColor: theme.surface, borderTopColor: theme.border }]}>
        <View style={styles.priceContainer}>
          <Text style={[styles.priceLabel, { color: theme.textSecondary }]}>Price from</Text>
          <Text style={[styles.priceValue, { color: theme.textPrimary }]}>
            {formatCurrency(event.minPrice, event.currency)}
          </Text>
        </View>
        <Button
          label="Book Now"
          onPress={() => router.push('/(app)/seat-selection')}
          disabled={isSoldOut}
          style={{ flex: 1, marginLeft: Spacing.md }}
        />
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  center: { flex: 1, alignItems: 'center', justifyContent: 'center' },
  container: { flex: 1 },
  imageContainer: { height: 300, position: 'relative' },
  image: { width: '100%', height: '100%', resizeMode: 'cover' },
  backButton: {
    position: 'absolute',
    left: Spacing.md,
    width: 40,
    height: 40,
    borderRadius: 20,
    backgroundColor: 'rgba(0,0,0,0.5)',
    alignItems: 'center',
    justifyContent: 'center',
  },
  backIcon: { color: '#fff', fontSize: 24, lineHeight: 28 },
  content: { padding: Spacing.md },
  header: { marginBottom: Spacing.lg },
  title: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.xl, marginBottom: Spacing.xs },
  badges: { flexDirection: 'row', gap: Spacing.sm },
  infoGrid: {
    flexDirection: 'row',
    borderRadius: Radius.lg,
    padding: Spacing.md,
    marginBottom: Spacing.xl,
  },
  infoCol: { flex: 1, gap: 2 },
  divider: { width: 1, marginHorizontal: Spacing.md },
  infoLabel: { fontFamily: Typography.fontFamily.medium, fontSize: Typography.size.xs, textTransform: 'uppercase' },
  infoVal: { fontFamily: Typography.fontFamily.semiBold, fontSize: Typography.size.base },
  infoSub: { fontFamily: Typography.fontFamily.regular, fontSize: Typography.size.sm },
  section: { marginBottom: Spacing.xl },
  sectionTitle: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.lg, marginBottom: Spacing.sm },
  description: { fontFamily: Typography.fontFamily.regular, fontSize: Typography.size.base, lineHeight: Typography.lineHeight.relaxed },
  organizerRow: { flexDirection: 'row', alignItems: 'center', gap: Spacing.md },
  organizerInfo: { flex: 1 },
  organizerName: { fontFamily: Typography.fontFamily.semiBold, fontSize: Typography.size.base },
  organizerSub: { fontFamily: Typography.fontFamily.regular, fontSize: Typography.size.sm },
  ticketRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    paddingVertical: Spacing.sm,
    borderBottomWidth: StyleSheet.hairlineWidth,
  },
  ticketName: { fontFamily: Typography.fontFamily.semiBold, fontSize: Typography.size.base },
  ticketAvailable: { fontFamily: Typography.fontFamily.regular, fontSize: Typography.size.xs, marginTop: 2 },
  ticketPrice: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.md },
  bottomBar: {
    position: 'absolute',
    bottom: 0,
    left: 0,
    right: 0,
    flexDirection: 'row',
    padding: Spacing.md,
    paddingBottom: Spacing.xl, // safe area approx
    borderTopWidth: 1,
  },
  priceContainer: { flex: 1, justifyContent: 'center' },
  priceLabel: { fontFamily: Typography.fontFamily.medium, fontSize: Typography.size.xs },
  priceValue: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.xl },
});
