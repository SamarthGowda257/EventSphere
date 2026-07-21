import React from 'react';
import { StyleSheet, Pressable, ViewStyle, StyleProp, ActivityIndicator, Text } from 'react-native';
import { useTheme } from '@/hooks/useTheme';
import { Colors, Radius, Shadows, Typography } from '@/constants/theme';
import Animated, { FadeInDown, FadeOutDown } from 'react-native-reanimated';

interface FABProps {
  icon: string;
  onPress: () => void;
  style?: StyleProp<ViewStyle>;
  isLoading?: boolean;
}

export function FAB({ icon, onPress, style, isLoading }: FABProps) {
  const theme = useTheme();

  return (
    <Animated.View 
      entering={FadeInDown.springify()} 
      exiting={FadeOutDown}
      style={[styles.container, style]}
    >
      <Pressable
        onPress={onPress}
        disabled={isLoading}
        style={({ pressed }) => [
          styles.button,
          {
            backgroundColor: theme.primary,
            opacity: pressed || isLoading ? 0.8 : 1,
            transform: [{ scale: pressed ? 0.95 : 1 }],
          },
          Shadows.md,
        ]}
      >
        {isLoading ? (
          <ActivityIndicator color={Colors.neutral[50]} />
        ) : (
          <Text style={styles.icon}>{icon}</Text>
        )}
      </Pressable>
    </Animated.View>
  );
}

const styles = StyleSheet.create({
  container: {
    position: 'absolute',
    bottom: 24,
    right: 24,
    zIndex: 999,
  },
  button: {
    width: 60,
    height: 60,
    borderRadius: 30, // perfect circle
    alignItems: 'center',
    justifyContent: 'center',
  },
  icon: {
    fontSize: 28,
    color: Colors.neutral[50], // Usually white for FAB icons
  },
});
