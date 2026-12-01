import { View, Text, StyleSheet } from 'react-native';
import { useTranslation } from 'react-i18next';
import { Colors, Spacing, Typography } from '../../src/constants/tokens';

export default function ProfileScreen() {
  const { t } = useTranslation();
  return (
    <View style={styles.container}>
      <Text style={styles.placeholder}>{t('nav.profile')}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: Colors.background, alignItems: 'center', justifyContent: 'center' },
  placeholder: { fontSize: Typography.fontSize.lg, color: Colors.textSecondary, marginTop: Spacing.md },
});
