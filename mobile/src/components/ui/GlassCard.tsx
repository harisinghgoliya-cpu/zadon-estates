import React from 'react';
import { View, StyleSheet, ViewProps, Platform } from 'react-native';
import { Colors, Radius } from '../../constants/tokens';

interface GlassCardProps extends ViewProps {
  children: React.ReactNode;
}

export function GlassCard({ children, style, ...props }: GlassCardProps) {
  return (
    <View style={[styles.card, style]} {...props}>
      {children}
    </View>
  );
}

// Solid fallback for devices without blur support
const cardBg = Platform.select({
  android: 'rgba(255,255,255,0.92)',
  ios: Colors.glass,
  default: Colors.glass,
});

const styles = StyleSheet.create({
  card: {
    backgroundColor: cardBg,
    borderRadius: Radius.card,
    borderWidth: 1,
    borderColor: Colors.border,
    padding: 16,
  },
});
