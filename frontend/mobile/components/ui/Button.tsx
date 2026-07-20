import React from 'react';
import {
  ActivityIndicator,
  Pressable,
  StyleSheet,
  Text,
  type PressableProps,
  type ViewStyle,
} from 'react-native';
import Animated, {
  useAnimatedStyle,
  useSharedValue,
  withSpring,
} from 'react-native-reanimated';
import { useTheme } from '@/hooks/useTheme';
import { Radius, Spacing, Typography } from '@/constants/theme';

const AnimatedPressable = Animated.createAnimatedComponent(Pressable);

type ButtonVariant = 'primary' | 'secondary' | 'ghost' | 'danger';
type ButtonSize    = 'sm' | 'md' | 'lg';

interface ButtonProps extends PressableProps {
  label: string;
  variant?: ButtonVariant;
  size?: ButtonSize;
  isLoading?: boolean;
  leftIcon?: React.ReactNode;
  style?: ViewStyle;
  fullWidth?: boolean;
}

export function Button({
  label,
  variant = 'primary',
  size = 'md',
  isLoading = false,
  leftIcon,
  style,
  fullWidth = false,
  disabled,
  onPress,
  ...rest
}: ButtonProps) {
  const theme = useTheme();
  const scale = useSharedValue(1);

  const animStyle = useAnimatedStyle(() => ({
    transform: [{ scale: scale.value }],
  }));

  const handlePressIn = () => {
    scale.value = withSpring(0.96, { damping: 15, stiffness: 400 });
  };
  const handlePressOut = () => {
    scale.value = withSpring(1, { damping: 15, stiffness: 400 });
  };

  const bg: Record<ButtonVariant, string> = {
    primary:   theme.primary,
    secondary: theme.surfaceVariant,
    ghost:     'transparent',
    danger:    theme.error,
  };

  const textColor: Record<ButtonVariant, string> = {
    primary:   '#ffffff',
    secondary: theme.textPrimary,
    ghost:     theme.primary,
    danger:    '#ffffff',
  };

  const paddingV: Record<ButtonSize, number> = { sm: 10, md: 14, lg: 18 };
  const fontSize: Record<ButtonSize, number>  = { sm: Typography.size.sm, md: Typography.size.base, lg: Typography.size.md };

  const isDisabled = disabled || isLoading;

  return (
    <AnimatedPressable
      style={[
        animStyle,
        styles.base,
        {
          backgroundColor: bg[variant],
          borderColor: variant === 'secondary' ? theme.border : 'transparent',
          borderWidth: variant === 'secondary' ? 1 : 0,
          paddingVertical: paddingV[size],
          opacity: isDisabled ? 0.55 : 1,
          alignSelf: fullWidth ? 'stretch' : 'flex-start',
        },
        style,
      ]}
      onPressIn={handlePressIn}
      onPressOut={handlePressOut}
      onPress={onPress}
      disabled={isDisabled}
      {...rest}
    >
      {isLoading ? (
        <ActivityIndicator color={textColor[variant]} size="small" />
      ) : (
        <>
          {leftIcon}
          <Text
            style={[
              styles.label,
              { color: textColor[variant], fontSize: fontSize[size] },
              leftIcon ? { marginLeft: Spacing.sm } : null,
            ]}
          >
            {label}
          </Text>
        </>
      )}
    </AnimatedPressable>
  );
}

const styles = StyleSheet.create({
  base: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'center',
    borderRadius: Radius.md,
    paddingHorizontal: Spacing.lg,
  },
  label: {
    fontFamily: Typography.fontFamily.semiBold,
    letterSpacing: 0.2,
  },
});
