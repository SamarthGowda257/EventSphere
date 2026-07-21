import React from 'react';
import { View, Text, Image, StyleSheet, type ViewStyle, type ImageStyle } from 'react-native';
import { useTheme } from '@/hooks/useTheme';
import { Radius, Typography } from '@/constants/theme';
import { getInitials } from '@/utils/format.utils';

interface AvatarProps {
  name: string;
  uri?: string;
  size?: number;
  style?: ViewStyle;
}

export function Avatar({ name, uri, size = 40, style }: AvatarProps) {
  const theme = useTheme();

  if (uri) {
    return (
      <Image
        source={{ uri }}
        style={[
          styles.image,
          { width: size, height: size, borderRadius: size / 2 } as ImageStyle,
        ]}
      />
    );
  }

  return (
    <View
      style={[
        styles.placeholder,
        {
          width: size,
          height: size,
          borderRadius: size / 2,
          backgroundColor: theme.primary,
        },
        style,
      ]}
    >
      <Text
        style={[
          styles.initials,
          { color: '#fff', fontSize: size * 0.36 },
        ]}
      >
        {getInitials(name)}
      </Text>
    </View>
  );
}

const styles = StyleSheet.create({
  image: { resizeMode: 'cover' },
  placeholder: { alignItems: 'center', justifyContent: 'center' },
  initials: { fontFamily: Typography.fontFamily.semiBold },
});
