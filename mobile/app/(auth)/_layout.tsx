import { Stack } from 'expo-router';
import { Colors } from '../../src/constants/tokens';

export default function AuthLayout() {
  return (
    <Stack
      screenOptions={{
        headerStyle: { backgroundColor: Colors.background },
        headerTintColor: Colors.primary,
        headerShadowVisible: false,
        headerBackTitle: '',
        contentStyle: { backgroundColor: Colors.background },
      }}
    >
      <Stack.Screen name="sign-in" options={{ title: '', headerShown: false }} />
      <Stack.Screen name="verify-otp" options={{ title: '', headerShown: false }} />
      <Stack.Screen name="complete-profile" options={{ title: '', headerShown: false }} />
      <Stack.Screen name="select-role" options={{ title: '', headerShown: false }} />
    </Stack>
  );
}
