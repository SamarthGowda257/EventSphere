import { useColorScheme } from 'react-native';
import { useUIStore } from '@/store/ui.store';
import { DarkTheme, LightTheme, type Theme } from '@/constants/theme';

export function useTheme(): Theme {
  const systemScheme = useColorScheme();
  const { colorScheme, resolvedScheme, setResolvedScheme } = useUIStore();

  const effective =
    colorScheme === 'system'
      ? (systemScheme ?? 'light')
      : colorScheme;

  // Keep resolved scheme in sync (no side effect in render — just read)
  if (effective !== resolvedScheme) {
    // Use queueMicrotask to avoid state update during render
    queueMicrotask(() => setResolvedScheme(effective));
  }

  return effective === 'dark' ? DarkTheme : LightTheme;
}
