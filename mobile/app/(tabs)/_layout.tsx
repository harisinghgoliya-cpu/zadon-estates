import { Tabs } from 'expo-router';
import React from 'react';
import { Text, View, StyleSheet } from 'react-native';
import { useTranslation } from 'react-i18next';
import { Colors } from '../../src/constants/tokens';
import { useUnreadCount } from '../../src/api/notifications';

function BellIcon({ focused, unread }: { focused: boolean; unread: number }) {
  return (
    <View style={bellStyles.container}>
      {/* Simple bell using Unicode; replace with an icon library icon if available */}
      <Text
        style={[
          bellStyles.icon,
          { color: focused ? Colors.primary : Colors.textSecondary },
        ]}
        accessibilityElementsHidden
      >
        🔔
      </Text>
      {unread > 0 && (
        <View
          style={bellStyles.badge}
          accessibilityLabel={`${unread} unread notifications`}
        >
          <Text style={bellStyles.badgeText}>{unread > 99 ? '99+' : unread}</Text>
        </View>
      )}
    </View>
  );
}

function NotificationTabIcon({ focused }: { focused: boolean }) {
  const { data: unread = 0 } = useUnreadCount();
  return <BellIcon focused={focused} unread={unread} />;
}

export default function TabsLayout() {
  const { t } = useTranslation();
  return (
    <Tabs
      screenOptions={{
        tabBarActiveTintColor: Colors.primary,
        tabBarInactiveTintColor: Colors.textSecondary,
        tabBarStyle: { backgroundColor: 'rgba(255,255,255,0.92)' },
        headerStyle: { backgroundColor: Colors.background },
        headerTintColor: Colors.primary,
      }}
    >
      <Tabs.Screen name="index" options={{ title: t('nav.home') }} />
      <Tabs.Screen name="search" options={{ title: t('nav.search') }} />
      <Tabs.Screen
        name="post"
        options={{
          title: t('nav.post'),
          tabBarAccessibilityLabel: t('nav.post'),
        }}
      />
      <Tabs.Screen name="leads" options={{ title: t('nav.leads') }} />
      <Tabs.Screen
        name="notifications"
        options={{
          title: t('nav.notifications'),
          tabBarIcon: ({ focused }) => <NotificationTabIcon focused={focused} />,
          tabBarAccessibilityLabel: t('nav.notifications'),
        }}
      />
      <Tabs.Screen name="profile" options={{ title: t('nav.profile') }} />
    </Tabs>
  );
}

const bellStyles = StyleSheet.create({
  container: {
    width: 28,
    height: 28,
    alignItems: 'center',
    justifyContent: 'center',
  },
  icon: {
    fontSize: 20,
  },
  badge: {
    position: 'absolute',
    top: -2,
    right: -4,
    minWidth: 16,
    height: 16,
    borderRadius: 8,
    backgroundColor: '#D32F2F',
    alignItems: 'center',
    justifyContent: 'center',
    paddingHorizontal: 3,
  },
  badgeText: {
    color: '#FFFFFF',
    fontSize: 10,
    fontWeight: '700',
    lineHeight: 14,
  },
});
