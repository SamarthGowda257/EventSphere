import React from 'react';
import {
  StyleSheet,
  Text,
  View,
  Pressable,
  Dimensions,
} from 'react-native';
import { useRouter } from 'expo-router';
import { LinearGradient } from 'expo-linear-gradient';
import Animated, {
  useSharedValue,
  useAnimatedStyle,
  withRepeat,
  withTiming,
  withDelay,
  withSpring,
  FadeInDown,
} from 'react-native-reanimated';
import { useEffect } from 'react';
import { Button } from '@/components/ui/Button';
import { Colors, Spacing, Typography, Radius } from '@/constants/theme';

const { width, height } = Dimensions.get('window');

export default function WelcomeScreen() {
  const router = useRouter();

  const orb1Y  = useSharedValue(0);
  const orb2Y  = useSharedValue(0);
  const orb3Y  = useSharedValue(0);

  useEffect(() => {
    orb1Y.value = withRepeat(withTiming(-18, { duration: 3200 }), -1, true);
    orb2Y.value = withDelay(800,  withRepeat(withTiming(-14, { duration: 2800 }), -1, true));
    orb3Y.value = withDelay(1600, withRepeat(withTiming(-22, { duration: 3600 }), -1, true));
  }, []);

  const orb1Style = useAnimatedStyle(() => ({ transform: [{ translateY: orb1Y.value }] }));
  const orb2Style = useAnimatedStyle(() => ({ transform: [{ translateY: orb2Y.value }] }));
  const orb3Style = useAnimatedStyle(() => ({ transform: [{ translateY: orb3Y.value }] }));

  return (
    <View style={styles.root}>
      {/* Dark gradient background */}
      <LinearGradient
        colors={['#070d1a', '#0f172a', '#1a0a2e']}
        style={StyleSheet.absoluteFill}
      />

      {/* Floating orbs */}
      <Animated.View style={[styles.orb, styles.orb1, orb1Style]} />
      <Animated.View style={[styles.orb, styles.orb2, orb2Style]} />
      <Animated.View style={[styles.orb, styles.orb3, orb3Style]} />

      {/* Content */}
      <View style={styles.content}>
        {/* Logo / Icon */}
        <Animated.View entering={FadeInDown.delay(100).springify()} style={styles.logoContainer}>
          <LinearGradient
            colors={[Colors.primary[400], Colors.primary[600]]}
            style={styles.logoCircle}
          >
            <Text style={styles.logoEmoji}>🎭</Text>
          </LinearGradient>
        </Animated.View>

        {/* Headline */}
        <Animated.View entering={FadeInDown.delay(200).springify()}>
          <Text style={styles.brand}>EventSphere</Text>
          <Text style={styles.headline}>
            Discover &amp; Book{'\n'}Unforgettable Events
          </Text>
          <Text style={styles.subtitle}>
            Your premium gateway to concerts, conferences, sports, and more — all in one place.
          </Text>
        </Animated.View>

        {/* Feature chips */}
        <Animated.View entering={FadeInDown.delay(350).springify()} style={styles.chips}>
          {['🎵 Live Music', '🏆 Sports', '🎤 Conferences', '🎨 Arts'].map((chip) => (
            <View key={chip} style={styles.chip}>
              <Text style={styles.chipText}>{chip}</Text>
            </View>
          ))}
        </Animated.View>

        {/* CTA Buttons */}
        <Animated.View entering={FadeInDown.delay(500).springify()} style={styles.actions}>
          <Button
            label="Get Started"
            onPress={() => router.push('/(auth)/register')}
            fullWidth
            size="lg"
            style={styles.primaryBtn}
          />
          <Pressable onPress={() => router.push('/(auth)/login')} style={styles.loginBtn}>
            <Text style={styles.loginBtnText}>
              Already have an account?{' '}
              <Text style={styles.loginBtnAccent}>Log In</Text>
            </Text>
          </Pressable>
        </Animated.View>
      </View>
    </View>
  );
}

const ORB_SIZE = 280;

const styles = StyleSheet.create({
  root: { flex: 1 },
  orb: {
    position: 'absolute',
    borderRadius: ORB_SIZE / 2,
    opacity: 0.18,
  },
  orb1: {
    width: ORB_SIZE,
    height: ORB_SIZE,
    backgroundColor: Colors.primary[500],
    top: -60,
    right: -80,
  },
  orb2: {
    width: ORB_SIZE * 0.75,
    height: ORB_SIZE * 0.75,
    backgroundColor: '#7c3aed', // purple
    top: height * 0.3,
    left: -100,
  },
  orb3: {
    width: ORB_SIZE * 0.6,
    height: ORB_SIZE * 0.6,
    backgroundColor: Colors.primary[400],
    bottom: 80,
    right: -40,
  },
  content: {
    flex: 1,
    justifyContent: 'center',
    paddingHorizontal: Spacing.xl,
    paddingBottom: Spacing['3xl'],
    gap: Spacing.xl,
  },
  logoContainer: {
    alignItems: 'flex-start',
  },
  logoCircle: {
    width: 72,
    height: 72,
    borderRadius: 20,
    alignItems: 'center',
    justifyContent: 'center',
  },
  logoEmoji: { fontSize: 36 },
  brand: {
    fontFamily: Typography.fontFamily.bold,
    fontSize: Typography.size.sm,
    color: Colors.primary[400],
    letterSpacing: 3,
    textTransform: 'uppercase',
    marginBottom: Spacing.sm,
  },
  headline: {
    fontFamily: Typography.fontFamily.bold,
    fontSize: 38,
    color: '#f1f5f9',
    lineHeight: 44,
    marginBottom: Spacing.md,
  },
  subtitle: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.base,
    color: Colors.neutral[400],
    lineHeight: 24,
  },
  chips: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: Spacing.sm,
  },
  chip: {
    backgroundColor: 'rgba(99,102,241,0.15)',
    borderWidth: 1,
    borderColor: 'rgba(99,102,241,0.3)',
    borderRadius: Radius.full,
    paddingHorizontal: Spacing.md,
    paddingVertical: 6,
  },
  chipText: {
    color: Colors.primary[300],
    fontFamily: Typography.fontFamily.medium,
    fontSize: Typography.size.sm,
  },
  actions: { gap: Spacing.md },
  primaryBtn: {
    // gradient-like appearance via the brand color already
  },
  loginBtn: {
    alignItems: 'center',
    paddingVertical: Spacing.sm,
  },
  loginBtnText: {
    fontFamily: Typography.fontFamily.regular,
    fontSize: Typography.size.base,
    color: Colors.neutral[400],
  },
  loginBtnAccent: {
    fontFamily: Typography.fontFamily.semiBold,
    color: Colors.primary[400],
  },
});
