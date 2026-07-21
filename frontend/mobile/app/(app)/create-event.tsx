import React, { useState } from 'react';
import { StyleSheet, View, Text, ScrollView, Alert, Pressable } from 'react-native';
import { useRouter } from 'expo-router';
import { Screen } from '@/components/layout/Screen';
import { Input } from '@/components/ui/Input';
import { Button } from '@/components/ui/Button';
import { ErrorBanner } from '@/components/ui/ErrorBanner';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography, Radius } from '@/constants/theme';
import { useCreateEvent } from '@/features/events/hooks/useEvents';
import type { CreateEventRequest } from '@/types/event.types';

// Hardcoded Categories for MVP since we don't have a GET /categories hook yet
const CATEGORIES = [
  { id: '11111111-1111-1111-1111-111111111111', name: 'Music' },
  { id: '22222222-2222-2222-2222-222222222222', name: 'Tech' },
  { id: '33333333-3333-3333-3333-333333333333', name: 'Sports' },
  { id: '44444444-4444-4444-4444-444444444444', name: 'Arts' },
  { id: '55555555-5555-5555-5555-555555555555', name: 'Business' },
];

export default function CreateEventScreen() {
  const theme = useTheme();
  const router = useRouter();
  const { mutateAsync: createEvent, isPending } = useCreateEvent();

  const [form, setForm] = useState<Partial<CreateEventRequest>>({
    title: '',
    description: '',
    venue: '',
    city: '',
    categoryId: CATEGORIES[1].id, // Default to Tech
    startsAt: '',
    endsAt: '',
    capacity: 0,
    price: 0,
    imageUrl: '',
  });

  const [error, setError] = useState<string | null>(null);

  const handleChange = (field: keyof CreateEventRequest, value: string | number) => {
    setForm(prev => ({ ...prev, [field]: value }));
    setError(null);
  };

  const validate = (): boolean => {
    if (!form.title || !form.description || !form.venue || !form.city || !form.startsAt || !form.endsAt) {
      setError('Please fill in all required fields.');
      return false;
    }

    if ((form.capacity ?? 0) <= 0) {
      setError('Capacity must be greater than 0.');
      return false;
    }

    if ((form.price ?? 0) < 0) {
      setError('Price cannot be negative.');
      return false;
    }

    // Basic date format validation (ISO 8601 or similar parsable string)
    const start = new Date(form.startsAt);
    const end = new Date(form.endsAt);

    if (isNaN(start.getTime()) || isNaN(end.getTime())) {
      setError('Please enter valid dates (e.g. 2026-08-01T10:00:00).');
      return false;
    }

    if (end <= start) {
      setError('End time must be after start time.');
      return false;
    }

    return true;
  };

  const handleSubmit = async () => {
    if (!validate()) return;

    try {
      await createEvent(form as CreateEventRequest);
      Alert.alert('Success', 'Event created successfully!', [
        { text: 'OK', onPress: () => router.back() }
      ]);
    } catch (err: any) {
      // Safely access backend error response
      const apiError = err?.response?.data?.message || err?.message || 'Failed to create event.';
      setError(apiError);
    }
  };

  return (
    <Screen style={styles.container}>
      <View style={styles.header}>
        <Pressable onPress={() => router.back()} style={styles.backButton}>
          <Text style={[styles.backText, { color: theme.primary }]}>Cancel</Text>
        </Pressable>
        <Text style={[styles.title, { color: theme.textPrimary }]}>Create Event</Text>
        <View style={styles.headerRight} />
      </View>

      <ScrollView contentContainerStyle={styles.scrollContent} keyboardShouldPersistTaps="handled">
        {error && <ErrorBanner message={error} onDismiss={() => setError(null)} />}

        <View style={styles.section}>
          <Text style={[styles.sectionTitle, { color: theme.textSecondary }]}>Basic Info</Text>
          <Input
            placeholder="Event Title"
            value={form.title}
            onChangeText={(text) => handleChange('title', text)}
            containerStyle={styles.input}
          />
          <Input
            placeholder="Description"
            value={form.description}
            onChangeText={(text) => handleChange('description', text)}
            containerStyle={styles.input}
            multiline
            numberOfLines={4}
          />
          <Input
            placeholder="Image URL (Optional)"
            value={form.imageUrl}
            onChangeText={(text) => handleChange('imageUrl', text)}
            containerStyle={styles.input}
            autoCapitalize="none"
          />
        </View>

        <View style={styles.section}>
          <Text style={[styles.sectionTitle, { color: theme.textSecondary }]}>Location</Text>
          <Input
            placeholder="Venue"
            value={form.venue}
            onChangeText={(text) => handleChange('venue', text)}
            containerStyle={styles.input}
          />
          <Input
            placeholder="City"
            value={form.city}
            onChangeText={(text) => handleChange('city', text)}
            containerStyle={styles.input}
          />
        </View>

        <View style={styles.section}>
          <Text style={[styles.sectionTitle, { color: theme.textSecondary }]}>Date & Time</Text>
          <Input
            placeholder="Start Time (e.g. 2026-08-01T10:00:00)"
            value={form.startsAt}
            onChangeText={(text) => handleChange('startsAt', text)}
            containerStyle={styles.input}
          />
          <Input
            placeholder="End Time (e.g. 2026-08-01T18:00:00)"
            value={form.endsAt}
            onChangeText={(text) => handleChange('endsAt', text)}
            containerStyle={styles.input}
          />
        </View>

        <View style={styles.section}>
          <Text style={[styles.sectionTitle, { color: theme.textSecondary }]}>Category</Text>
          <View style={styles.categoryContainer}>
            {CATEGORIES.map((cat) => {
              const isSelected = form.categoryId === cat.id;
              return (
                <Pressable
                  key={cat.id}
                  onPress={() => handleChange('categoryId', cat.id)}
                  style={[
                    styles.categoryChip,
                    { 
                      backgroundColor: isSelected ? theme.primary : theme.surfaceVariant,
                      borderColor: isSelected ? theme.primary : theme.border
                    }
                  ]}
                >
                  <Text style={[
                    styles.categoryText, 
                    { color: isSelected ? '#fff' : theme.textPrimary }
                  ]}>
                    {cat.name}
                  </Text>
                </Pressable>
              );
            })}
          </View>
        </View>

        <View style={styles.section}>
          <Text style={[styles.sectionTitle, { color: theme.textSecondary }]}>Ticketing</Text>
          <Input
            placeholder="Capacity"
            value={form.capacity ? String(form.capacity) : ''}
            onChangeText={(text) => handleChange('capacity', parseInt(text) || 0)}
            keyboardType="number-pad"
            containerStyle={styles.input}
          />
          <Input
            placeholder="Price ($)"
            value={form.price !== undefined ? String(form.price) : ''}
            onChangeText={(text) => handleChange('price', parseFloat(text) || 0)}
            keyboardType="decimal-pad"
            containerStyle={styles.input}
          />
        </View>

        <Button
          label="Publish Event"
          onPress={handleSubmit}
          isLoading={isPending}
          fullWidth
          size="lg"
          style={styles.submitButton}
        />
      </ScrollView>
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  header: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    paddingHorizontal: Spacing.md,
    paddingTop: Spacing.xl,
    paddingBottom: Spacing.sm,
  },
  backButton: { padding: Spacing.xs },
  backText: { fontFamily: Typography.fontFamily.medium, fontSize: Typography.size.base },
  title: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.lg },
  headerRight: { width: 50 }, // For balance
  scrollContent: { padding: Spacing.md, paddingBottom: 100 },
  section: { marginBottom: Spacing.xl },
  sectionTitle: {
    fontFamily: Typography.fontFamily.semiBold,
    fontSize: Typography.size.sm,
    textTransform: 'uppercase',
    letterSpacing: 1,
    marginBottom: Spacing.sm,
    marginLeft: Spacing.xs,
  },
  input: { marginBottom: Spacing.md },
  categoryContainer: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: Spacing.sm,
  },
  categoryChip: {
    paddingHorizontal: Spacing.lg,
    paddingVertical: Spacing.sm,
    borderRadius: Radius.full,
    borderWidth: 1,
  },
  categoryText: {
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.sm,
  },
  submitButton: { marginTop: Spacing.md },
});
