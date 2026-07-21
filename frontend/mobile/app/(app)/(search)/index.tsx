import React, { useState } from 'react';
import { StyleSheet, View, Text, FlatList, ActivityIndicator } from 'react-native';
import { Screen } from '@/components/layout/Screen';
import { useTheme } from '@/hooks/useTheme';
import { Spacing, Typography } from '@/constants/theme';
import { Input } from '@/components/ui/Input';
import { useSearchEvents } from '@/features/events/hooks/useEvents';
import { EventCard } from '@/features/events/components/EventCard';
import { useDebounce } from '@/hooks/useDebounce';

export default function SearchScreen() {
  const theme = useTheme();
  const [query, setQuery] = useState('');
  const [debouncedQuery, setDebouncedQuery] = useState('');

  const updateSearch = useDebounce((q: string) => setDebouncedQuery(q), 500) as (q: string) => void;

  const handleTextChange = (text: string) => {
    setQuery(text);
    updateSearch(text);
  };

  const { data, isLoading } = useSearchEvents({ query: debouncedQuery });

  return (
    <Screen style={styles.container}>
      <View style={styles.header}>
        <Text style={[styles.title, { color: theme.textPrimary }]}>Search</Text>
        <Input
          placeholder="Search events, artists, venues..."
          value={query}
          onChangeText={handleTextChange}
          leftIcon={<Text>🔍</Text>}
          containerStyle={{ marginTop: Spacing.md }}
        />
      </View>

      {isLoading && <ActivityIndicator size="large" color={theme.primary} style={{ marginTop: Spacing.xl }} />}

      {!isLoading && data?.items?.length === 0 && (
        <View style={styles.emptyState}>
          <Text style={{ fontSize: 40, marginBottom: Spacing.md }}>🤷‍♂️</Text>
          <Text style={[styles.emptyText, { color: theme.textSecondary }]}>
            No events found for "{debouncedQuery}"
          </Text>
        </View>
      )}

      {!isLoading && data && data.items.length > 0 && (
        <FlatList
          data={data.items}
          keyExtractor={(item) => item.id}
          contentContainerStyle={styles.list}
          ItemSeparatorComponent={() => <View style={{ height: Spacing.lg }} />}
          renderItem={({ item }) => <EventCard event={item} width={undefined} />} // full width
        />
      )}
    </Screen>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1 },
  header: { padding: Spacing.md, paddingBottom: Spacing.sm },
  title: { fontFamily: Typography.fontFamily.bold, fontSize: Typography.size.xl },
  list: { padding: Spacing.md, paddingBottom: 100 },
  emptyState: { flex: 1, alignItems: 'center', justifyContent: 'center' },
  emptyText: { fontFamily: Typography.fontFamily.medium, fontSize: Typography.size.md },
});
