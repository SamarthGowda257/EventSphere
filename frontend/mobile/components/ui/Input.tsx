import React, { useState } from 'react';
import {
  Pressable,
  StyleSheet,
  Text,
  TextInput,
  View,
  type TextInputProps,
  type ViewStyle,
} from 'react-native';
import Animated, {
  useAnimatedStyle,
  useSharedValue,
  withTiming,
} from 'react-native-reanimated';
import { useTheme } from '@/hooks/useTheme';
import { Radius, Spacing, Typography } from '@/constants/theme';

interface InputProps extends TextInputProps {
  label?: string;
  error?: string;
  hint?: string;
  leftIcon?: React.ReactNode;
  rightIcon?: React.ReactNode;
  containerStyle?: ViewStyle;
  onRightIconPress?: () => void;
}

export function Input({
  label,
  error,
  hint,
  leftIcon,
  rightIcon,
  containerStyle,
  onRightIconPress,
  onFocus,
  onBlur,
  ...rest
}: InputProps) {
  const theme = useTheme();
  const [isFocused, setIsFocused] = useState(false);

  const borderAnim = useSharedValue(0);
  const animBorder = useAnimatedStyle(() => ({
    borderColor: isFocused
      ? theme.borderFocus
      : error
      ? theme.error
      : theme.border,
  }));

  const handleFocus = (e: Parameters<NonNullable<TextInputProps['onFocus']>>[0]) => {
    setIsFocused(true);
    borderAnim.value = withTiming(1, { duration: 150 });
    onFocus?.(e);
  };

  const handleBlur = (e: Parameters<NonNullable<TextInputProps['onBlur']>>[0]) => {
    setIsFocused(false);
    borderAnim.value = withTiming(0, { duration: 150 });
    onBlur?.(e);
  };

  return (
    <View style={[styles.wrapper, containerStyle]}>
      {label ? (
        <Text style={[styles.label, { color: error ? theme.error : theme.textSecondary }]}>
          {label}
        </Text>
      ) : null}

      <Animated.View
        style={[
          styles.inputRow,
          animBorder,
          {
            backgroundColor: theme.surfaceVariant,
            borderColor: error ? theme.error : isFocused ? theme.borderFocus : theme.border,
          },
        ]}
      >
        {leftIcon ? <View style={styles.icon}>{leftIcon}</View> : null}

        <TextInput
          style={[
            styles.input,
            {
              color: theme.textPrimary,
              flex: 1,
              fontFamily: Typography.fontFamily.regular,
              fontSize: Typography.size.base,
            },
          ]}
          placeholderTextColor={theme.textDisabled}
          onFocus={handleFocus}
          onBlur={handleBlur}
          {...rest}
        />

        {rightIcon ? (
          <Pressable onPress={onRightIconPress} style={styles.icon}>
            {rightIcon}
          </Pressable>
        ) : null}
      </Animated.View>

      {error ? (
        <Text style={[styles.hint, { color: theme.error }]}>{error}</Text>
      ) : hint ? (
        <Text style={[styles.hint, { color: theme.textSecondary }]}>{hint}</Text>
      ) : null}
    </View>
  );
}

const styles = StyleSheet.create({
  wrapper: { gap: 6 },
  label: {
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.sm,
  },
  inputRow: {
    flexDirection: 'row',
    alignItems: 'center',
    borderRadius: Radius.md,
    borderWidth: 1.5,
    paddingHorizontal: Spacing.md,
    height: 52,
  },
  input: { paddingVertical: 0 },
  icon:  { marginHorizontal: 4 },
  hint: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.xs,
  },
});
