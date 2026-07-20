import { create } from 'zustand';
import AsyncStorage from '@react-native-async-storage/async-storage';

type ColorScheme = 'light' | 'dark' | 'system';

interface UIState {
  colorScheme: ColorScheme;
  resolvedScheme: 'light' | 'dark';
  setColorScheme: (scheme: ColorScheme) => Promise<void>;
  setResolvedScheme: (scheme: 'light' | 'dark') => void;
}

const THEME_KEY = 'es_color_scheme';

export const useUIStore = create<UIState>((set) => ({
  colorScheme: 'system',
  resolvedScheme: 'light',

  setColorScheme: async (scheme) => {
    await AsyncStorage.setItem(THEME_KEY, scheme);
    set({ colorScheme: scheme });
  },

  setResolvedScheme: (scheme) => {
    set({ resolvedScheme: scheme });
  },
}));

// Hydrate theme from AsyncStorage on startup
export async function hydrateTheme(): Promise<void> {
  const stored = await AsyncStorage.getItem(THEME_KEY);
  if (stored === 'light' || stored === 'dark' || stored === 'system') {
    useUIStore.getState().setColorScheme(stored);
  }
}
