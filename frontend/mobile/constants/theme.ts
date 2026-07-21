export const Colors = {
  // ── Brand ──────────────────────────────────────────────────────────────────
  primary: {
    50:  '#f0f4ff',
    100: '#e0e9ff',
    200: '#c7d7fe',
    300: '#a5b9fc',
    400: '#818ef8',
    500: '#6366f1', // main brand — indigo
    600: '#4f46e5',
    700: '#4338ca',
    800: '#3730a3',
    900: '#312e81',
  },
  accent: {
    400: '#fb923c',
    500: '#f97316', // orange accent
    600: '#ea6c0a',
  },
  success: {
    400: '#4ade80',
    500: '#22c55e',
  },
  warning: {
    400: '#fbbf24',
    500: '#f59e0b',
  },
  error: {
    400: '#f87171',
    500: '#ef4444',
  },

  // ── Neutral ─────────────────────────────────────────────────────────────────
  neutral: {
    0:   '#ffffff',
    50:  '#f8fafc',
    100: '#f1f5f9',
    200: '#e2e8f0',
    300: '#cbd5e1',
    400: '#94a3b8',
    500: '#64748b',
    600: '#475569',
    700: '#334155',
    800: '#1e293b',
    850: '#172033',
    900: '#0f172a',
    950: '#070d1a',
  },
} as const;

export const LightTheme = {
  // Surfaces
  background:     Colors.neutral[50],
  surface:        Colors.neutral[0],
  surfaceVariant: Colors.neutral[100],
  card:           Colors.neutral[0],

  // Text
  textPrimary:   Colors.neutral[900],
  textSecondary: Colors.neutral[500],
  textDisabled:  Colors.neutral[400],
  textInverse:   Colors.neutral[0],

  // Brand
  primary:       Colors.primary[500],
  primaryLight:  Colors.primary[100],
  accent:        Colors.accent[500],

  // States
  success:       Colors.success[500],
  error:         Colors.error[500],
  warning:       Colors.warning[500],

  // Borders
  border:        Colors.neutral[200],
  borderFocus:   Colors.primary[500],

  // Overlays
  overlay:       'rgba(0,0,0,0.5)',
  shimmer:       Colors.neutral[200],

  // Specific
  tabBar:        Colors.neutral[0],
  tabBarActive:  Colors.primary[500],
  tabBarInactive:Colors.neutral[400],
  statusBar:     'dark' as const,
} as const;

export const DarkTheme = {
  // Surfaces
  background:     Colors.neutral[950],
  surface:        Colors.neutral[900],
  surfaceVariant: Colors.neutral[850],
  card:           Colors.neutral[850],

  // Text
  textPrimary:   Colors.neutral[50],
  textSecondary: Colors.neutral[400],
  textDisabled:  Colors.neutral[600],
  textInverse:   Colors.neutral[900],

  // Brand
  primary:       Colors.primary[400],
  primaryLight:  Colors.primary[900],
  accent:        Colors.accent[400],

  // States
  success:       Colors.success[400],
  error:         Colors.error[400],
  warning:       Colors.warning[400],

  // Borders
  border:        Colors.neutral[800],
  borderFocus:   Colors.primary[400],

  // Overlays
  overlay:       'rgba(0,0,0,0.7)',
  shimmer:       Colors.neutral[800],

  // Specific
  tabBar:        Colors.neutral[900],
  tabBarActive:  Colors.primary[400],
  tabBarInactive:Colors.neutral[600],
  statusBar:     'light' as const,
} as const;

export type Theme = typeof LightTheme | typeof DarkTheme;

// ── Spacing (8pt grid) ──────────────────────────────────────────────────────
export const Spacing = {
  xs:   4,
  sm:   8,
  md:   16,
  lg:   24,
  xl:   32,
  '2xl':48,
  '3xl':64,
} as const;

// ── Typography ───────────────────────────────────────────────────────────────
export const Typography = {
  // Font families
  fontFamily: {
    regular: 'Inter-Regular',
    medium:  'Inter-Medium',
    semiBold:'Inter-SemiBold',
    bold:    'Inter-Bold',
  },
  // Scale
  size: {
    xs:   11,
    sm:   13,
    base: 15,
    md:   17,
    lg:   20,
    xl:   24,
    '2xl':28,
    '3xl':34,
    '4xl':40,
  },
  lineHeight: {
    tight:  1.2,
    normal: 1.5,
    relaxed:1.75,
  },
} as const;

// ── Border Radius ────────────────────────────────────────────────────────────
export const Radius = {
  sm:   6,
  md:   12,
  lg:   16,
  xl:   24,
  full: 9999,
} as const;

// ── Shadows ──────────────────────────────────────────────────────────────────
export const Shadows = {
  sm: {
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 1 },
    shadowOpacity: 0.08,
    shadowRadius: 4,
    elevation: 2,
  },
  md: {
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.12,
    shadowRadius: 12,
    elevation: 6,
  },
  lg: {
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 8 },
    shadowOpacity: 0.16,
    shadowRadius: 24,
    elevation: 12,
  },
} as const;
