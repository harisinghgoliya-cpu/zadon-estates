import { Tabs } from 'expo-router';
import { useTranslation } from 'react-i18next';
import { Colors } from '../../src/constants/tokens';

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
      <Tabs.Screen name="profile" options={{ title: t('nav.profile') }} />
    </Tabs>
  );
}
