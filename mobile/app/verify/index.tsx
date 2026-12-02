import React, { useState } from 'react';
import {
  View,
  Text,
  TextInput,
  TouchableOpacity,
  StyleSheet,
  ScrollView,
  Alert,
  ActivityIndicator,
} from 'react-native';
import * as ImagePicker from 'expo-image-picker';
import { useTranslation } from 'react-i18next';
import { Colors, Spacing, Typography, Radius } from '../../src/constants/tokens';
import { useKycStatus, useSubmitKyc } from '../../src/api/verification';
import { useGetMyProfile } from '../../src/api/auth';
import type { KycStatus } from '../../src/api/verification';

const TOTAL_STEPS = 4; // Aadhaar, PAN, RERA (conditional), Review

type DocAsset = { uri: string; name: string; type: string };

function StatusBanner({ status, reviewNote }: { status: KycStatus; reviewNote?: string }) {
  const { t } = useTranslation();
  if (status === 'Unverified') return null;

  const config: Record<
    Exclude<KycStatus, 'Unverified'>,
    { bg: string; textColor: string; label: string }
  > = {
    PendingKyc: {
      bg: 'rgba(25, 118, 210, 0.12)',
      textColor: '#1565C0',
      label: t('verification.status_pending'),
    },
    KycVerified: {
      bg: 'rgba(46, 125, 50, 0.12)',
      textColor: Colors.success,
      label: t('verification.status_verified'),
    },
    KycRejected: {
      bg: 'rgba(211, 47, 47, 0.12)',
      textColor: Colors.error,
      label: reviewNote
        ? `${t('verification.status_rejected')}: ${reviewNote}`
        : t('verification.status_rejected'),
    },
  };

  const c = config[status as Exclude<KycStatus, 'Unverified'>];
  return (
    <View style={[styles.banner, { backgroundColor: c.bg }]} accessibilityRole="alert">
      <Text style={[styles.bannerText, { color: c.textColor }]}>{c.label}</Text>
    </View>
  );
}

function StepIndicator({ step, total }: { step: number; total: number }) {
  const { t } = useTranslation();
  const labels = [
    t('verification.step_aadhaar'),
    t('verification.step_pan'),
    t('verification.step_rera'),
    t('verification.step_review'),
  ];
  return (
    <View style={styles.stepRow} accessibilityRole="progressbar" accessibilityValue={{ now: step, min: 1, max: total }}>
      {Array.from({ length: total }).map((_, i) => (
        <View key={i} style={styles.stepItem}>
          <View style={[styles.stepDot, i + 1 === step && styles.stepDotActive, i + 1 < step && styles.stepDotDone]}>
            <Text style={[styles.stepNum, (i + 1 === step || i + 1 < step) && styles.stepNumActive]}>
              {i + 1}
            </Text>
          </View>
          <Text style={[styles.stepLabel, i + 1 === step && styles.stepLabelActive]} numberOfLines={1}>
            {labels[i]}
          </Text>
        </View>
      ))}
    </View>
  );
}

export default function VerifyScreen() {
  const { t } = useTranslation();
  const { data: status, isLoading: statusLoading } = useKycStatus();
  const { data: profile } = useGetMyProfile();
  const { mutate: submitKyc, isPending } = useSubmitKyc();

  const isAgentOrBuilder =
    profile?.role === 'Agent' || profile?.role === 'Builder';
  const totalSteps = isAgentOrBuilder ? 4 : 3; // skip RERA step index but keep Review as last

  const [step, setStep] = useState(1);

  // Step 1 — Aadhaar
  const [digiLockerRef, setDigiLockerRef] = useState('');
  const [aadhaarLast4, setAadhaarLast4] = useState('');
  const [aadhaarDoc, setAadhaarDoc] = useState<DocAsset | null>(null);

  // Step 2 — PAN
  const [pan, setPan] = useState('');
  const [panDoc, setPanDoc] = useState<DocAsset | null>(null);

  // Step 3 — RERA
  const [reraNumber, setReraNumber] = useState('');

  const [errors, setErrors] = useState<Record<string, string>>({});
  const [submitted, setSubmitted] = useState(false);

  async function pickDocument(onPick: (asset: DocAsset) => void) {
    const { status: permStatus } = await ImagePicker.requestMediaLibraryPermissionsAsync();
    if (permStatus !== 'granted') {
      Alert.alert('Permission needed', 'Please allow access to your photo library.');
      return;
    }
    const result = await ImagePicker.launchImageLibraryAsync({
      mediaTypes: ['images'],
      allowsEditing: false,
      quality: 0.8,
    });
    if (!result.canceled && result.assets.length > 0) {
      const asset = result.assets[0];
      onPick({
        uri: asset.uri,
        name: asset.fileName ?? 'document.jpg',
        type: asset.mimeType ?? 'image/jpeg',
      });
    }
  }

  function validateStep1() {
    const e: Record<string, string> = {};
    if (!digiLockerRef.trim()) e.digiLockerRef = t('errors.required');
    if (aadhaarLast4.length !== 4) e.aadhaarLast4 = 'Enter exactly 4 digits';
    return e;
  }

  function validateStep2() {
    const e: Record<string, string> = {};
    const panRegex = /^[A-Z]{5}[0-9]{4}[A-Z]{1}$/;
    if (!panRegex.test(pan)) e.pan = 'Enter a valid PAN (e.g. ABCDE1234F)';
    return e;
  }

  function validateStep3() {
    const e: Record<string, string> = {};
    if (isAgentOrBuilder && !reraNumber.trim()) e.reraNumber = t('errors.required');
    return e;
  }

  function handleNext() {
    setErrors({});
    if (step === 1) {
      const e = validateStep1();
      if (Object.keys(e).length > 0) { setErrors(e); return; }
    }
    if (step === 2) {
      const e = validateStep2();
      if (Object.keys(e).length > 0) { setErrors(e); return; }
    }
    if (step === 3 && isAgentOrBuilder) {
      const e = validateStep3();
      if (Object.keys(e).length > 0) { setErrors(e); return; }
    }
    // Determine next step
    if (step === 2 && !isAgentOrBuilder) {
      // Skip RERA, go to Review (step 4 logically = step 3 visually)
      setStep(4);
    } else {
      setStep(s => Math.min(s + 1, 4));
    }
  }

  function handleBack() {
    setErrors({});
    if (step === 4 && !isAgentOrBuilder) {
      setStep(2);
    } else {
      setStep(s => Math.max(s - 1, 1));
    }
  }

  function handleSubmit() {
    const formData = new FormData();
    formData.append('digiLockerReference', digiLockerRef.trim());
    formData.append('aadhaarLastFour', aadhaarLast4);
    formData.append('pan', pan);
    if (reraNumber.trim()) formData.append('reraNumber', reraNumber.trim());
    if (aadhaarDoc) {
      formData.append('aadhaarDoc', {
        uri: aadhaarDoc.uri,
        name: aadhaarDoc.name,
        type: aadhaarDoc.type,
      } as unknown as Blob);
    }
    if (panDoc) {
      formData.append('panDoc', {
        uri: panDoc.uri,
        name: panDoc.name,
        type: panDoc.type,
      } as unknown as Blob);
    }
    submitKyc(formData, {
      onSuccess: () => setSubmitted(true),
      onError: () => setErrors({ form: t('errors.generic') }),
    });
  }

  if (statusLoading) {
    return (
      <View style={styles.centered}>
        <ActivityIndicator size="large" color={Colors.primary} accessibilityLabel="Loading verification status" />
      </View>
    );
  }

  if (submitted || status?.status === 'PendingKyc' || status?.status === 'KycVerified') {
    return (
      <ScrollView style={styles.container} contentContainerStyle={styles.scroll}>
        <Text style={styles.title}>{t('verification.title')}</Text>
        {submitted ? (
          <View style={[styles.banner, { backgroundColor: 'rgba(46,125,50,0.12)' }]} accessibilityRole="alert">
            <Text style={[styles.bannerText, { color: Colors.success }]}>
              {t('verification.submitted_success')}
            </Text>
          </View>
        ) : (
          <StatusBanner status={status!.status} reviewNote={status?.reviewNote} />
        )}
        <Text style={styles.privacyNote}>{t('verification.privacy_note')}</Text>
      </ScrollView>
    );
  }

  const isRejected = status?.status === 'KycRejected';

  return (
    <ScrollView style={styles.container} contentContainerStyle={styles.scroll} keyboardShouldPersistTaps="handled">
      <Text style={styles.title}>{t('verification.title')}</Text>
      <Text style={styles.subtitle}>{t('verification.subtitle')}</Text>

      {isRejected && (
        <StatusBanner status="KycRejected" reviewNote={status?.reviewNote} />
      )}

      <StepIndicator step={step} total={TOTAL_STEPS} />

      {/* Step 1 — Aadhaar */}
      {step === 1 && (
        <View style={styles.card}>
          <Text style={styles.sectionTitle}>{t('verification.aadhaar_section')}</Text>

          <Text style={styles.label}>{t('verification.aadhaar_ref')}</Text>
          <TextInput
            style={[styles.input, errors.digiLockerRef ? styles.inputError : null]}
            value={digiLockerRef}
            onChangeText={v => { setDigiLockerRef(v); setErrors(e => ({ ...e, digiLockerRef: '' })); }}
            placeholder="e.g. DL-2024-XXXXXX"
            placeholderTextColor={Colors.textSecondary}
            autoCapitalize="characters"
            accessibilityLabel={t('verification.aadhaar_ref')}
          />
          {errors.digiLockerRef ? <Text style={styles.errorText}>{errors.digiLockerRef}</Text> : null}

          <Text style={[styles.label, { marginTop: Spacing.md }]}>{t('verification.aadhaar_last4')}</Text>
          <TextInput
            style={[styles.input, errors.aadhaarLast4 ? styles.inputError : null]}
            value={aadhaarLast4}
            onChangeText={v => {
              if (/^\d{0,4}$/.test(v)) {
                setAadhaarLast4(v);
                setErrors(e => ({ ...e, aadhaarLast4: '' }));
              }
            }}
            placeholder="XXXX"
            placeholderTextColor={Colors.textSecondary}
            keyboardType="number-pad"
            maxLength={4}
            accessibilityLabel={t('verification.aadhaar_last4')}
          />
          {errors.aadhaarLast4 ? <Text style={styles.errorText}>{errors.aadhaarLast4}</Text> : null}

          <Text style={[styles.label, { marginTop: Spacing.md }]}>{t('verification.aadhaar_doc')}</Text>
          <TouchableOpacity
            style={styles.uploadBtn}
            onPress={() => pickDocument(setAadhaarDoc)}
            activeOpacity={0.8}
            accessibilityRole="button"
            accessibilityLabel={t('verification.aadhaar_doc')}
          >
            <Text style={styles.uploadBtnText}>
              {aadhaarDoc ? t('verification.document_selected') : t('verification.pick_document')}
            </Text>
          </TouchableOpacity>
          {aadhaarDoc && (
            <Text style={styles.docName} numberOfLines={1}>{aadhaarDoc.name}</Text>
          )}

          <View style={styles.noteBox}>
            <Text style={styles.noteText}>{t('verification.aadhaar_privacy_note')}</Text>
          </View>
        </View>
      )}

      {/* Step 2 — PAN */}
      {step === 2 && (
        <View style={styles.card}>
          <Text style={styles.sectionTitle}>{t('verification.pan_section')}</Text>

          <Text style={styles.label}>{t('verification.pan_number')}</Text>
          <TextInput
            style={[styles.input, errors.pan ? styles.inputError : null]}
            value={pan}
            onChangeText={v => { setPan(v.toUpperCase()); setErrors(e => ({ ...e, pan: '' })); }}
            placeholder="ABCDE1234F"
            placeholderTextColor={Colors.textSecondary}
            autoCapitalize="characters"
            maxLength={10}
            accessibilityLabel={t('verification.pan_number')}
          />
          {errors.pan ? <Text style={styles.errorText}>{errors.pan}</Text> : null}

          <Text style={[styles.label, { marginTop: Spacing.md }]}>{t('verification.pan_doc')}</Text>
          <TouchableOpacity
            style={styles.uploadBtn}
            onPress={() => pickDocument(setPanDoc)}
            activeOpacity={0.8}
            accessibilityRole="button"
            accessibilityLabel={t('verification.pan_doc')}
          >
            <Text style={styles.uploadBtnText}>
              {panDoc ? t('verification.document_selected') : t('verification.pick_document')}
            </Text>
          </TouchableOpacity>
          {panDoc && (
            <Text style={styles.docName} numberOfLines={1}>{panDoc.name}</Text>
          )}

          <View style={styles.noteBox}>
            <Text style={styles.noteText}>{t('verification.privacy_note')}</Text>
          </View>
        </View>
      )}

      {/* Step 3 — RERA (conditional) */}
      {step === 3 && isAgentOrBuilder && (
        <View style={styles.card}>
          <Text style={styles.sectionTitle}>{t('verification.rera_section')}</Text>

          <Text style={styles.label}>{t('verification.rera_number')}</Text>
          <TextInput
            style={[styles.input, errors.reraNumber ? styles.inputError : null]}
            value={reraNumber}
            onChangeText={v => { setReraNumber(v); setErrors(e => ({ ...e, reraNumber: '' })); }}
            placeholder="e.g. RAJ/A/2024/XXXXX"
            placeholderTextColor={Colors.textSecondary}
            autoCapitalize="characters"
            accessibilityLabel={t('verification.rera_number')}
          />
          {errors.reraNumber ? <Text style={styles.errorText}>{errors.reraNumber}</Text> : null}

          <View style={styles.noteBox}>
            <Text style={styles.noteText}>{t('verification.rera_note')}</Text>
          </View>
        </View>
      )}

      {/* Step 4 — Review & Submit */}
      {step === 4 && (
        <View style={styles.card}>
          <Text style={styles.sectionTitle}>{t('verification.step_review')}</Text>

          <View style={styles.reviewRow}>
            <Text style={styles.reviewLabel}>{t('verification.aadhaar_ref')}</Text>
            <Text style={styles.reviewValue}>{digiLockerRef || '—'}</Text>
          </View>
          <View style={styles.reviewRow}>
            <Text style={styles.reviewLabel}>{t('verification.aadhaar_last4')}</Text>
            <Text style={styles.reviewValue}>****{aadhaarLast4 || '—'}</Text>
          </View>
          {aadhaarDoc && (
            <View style={styles.reviewRow}>
              <Text style={styles.reviewLabel}>{t('verification.aadhaar_doc')}</Text>
              <Text style={styles.reviewValue} numberOfLines={1}>{aadhaarDoc.name}</Text>
            </View>
          )}
          <View style={styles.reviewRow}>
            <Text style={styles.reviewLabel}>{t('verification.pan_number')}</Text>
            <Text style={styles.reviewValue}>{pan ? `${pan.slice(0, 2)}****${pan.slice(-1)}` : '—'}</Text>
          </View>
          {panDoc && (
            <View style={styles.reviewRow}>
              <Text style={styles.reviewLabel}>{t('verification.pan_doc')}</Text>
              <Text style={styles.reviewValue} numberOfLines={1}>{panDoc.name}</Text>
            </View>
          )}
          {reraNumber ? (
            <View style={styles.reviewRow}>
              <Text style={styles.reviewLabel}>{t('verification.rera_number')}</Text>
              <Text style={styles.reviewValue}>{reraNumber}</Text>
            </View>
          ) : null}

          <View style={[styles.noteBox, { marginTop: Spacing.lg }]}>
            <Text style={styles.noteText}>{t('verification.privacy_note')}</Text>
          </View>

          {errors.form ? (
            <Text style={[styles.errorText, { marginTop: Spacing.sm }]}>{errors.form}</Text>
          ) : null}

          <TouchableOpacity
            style={[styles.submitBtn, isPending && styles.submitBtnDisabled]}
            onPress={handleSubmit}
            disabled={isPending}
            activeOpacity={0.85}
            accessibilityRole="button"
            accessibilityLabel={t('verification.submit')}
            accessibilityState={{ disabled: isPending }}
          >
            {isPending ? (
              <ActivityIndicator color={Colors.white} />
            ) : (
              <Text style={styles.submitBtnText}>{t('verification.submit')}</Text>
            )}
          </TouchableOpacity>
        </View>
      )}

      {/* Navigation buttons */}
      <View style={styles.navRow}>
        {step > 1 && (
          <TouchableOpacity
            style={styles.backBtn}
            onPress={handleBack}
            activeOpacity={0.8}
            accessibilityRole="button"
            accessibilityLabel={t('listings.back')}
          >
            <Text style={styles.backBtnText}>{t('listings.back')}</Text>
          </TouchableOpacity>
        )}
        {step < 4 && (
          <TouchableOpacity
            style={[styles.nextBtn, step === 1 && styles.nextBtnFull]}
            onPress={handleNext}
            activeOpacity={0.85}
            accessibilityRole="button"
            accessibilityLabel={t('listings.next')}
          >
            <Text style={styles.nextBtnText}>{t('listings.next')}</Text>
          </TouchableOpacity>
        )}
      </View>
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: Colors.background },
  scroll: { paddingHorizontal: Spacing.lg, paddingBottom: Spacing.xxl, paddingTop: Spacing.lg },
  centered: { flex: 1, alignItems: 'center', justifyContent: 'center' },
  title: {
    fontSize: Typography.fontSize.xl,
    fontWeight: '700',
    color: Colors.textPrimary,
    marginBottom: Spacing.xs,
  },
  subtitle: {
    fontSize: Typography.fontSize.sm,
    color: Colors.textSecondary,
    marginBottom: Spacing.lg,
  },
  banner: {
    borderRadius: Radius.md,
    padding: Spacing.md,
    marginBottom: Spacing.md,
  },
  bannerText: {
    fontSize: Typography.fontSize.sm,
    fontWeight: '600',
    lineHeight: Typography.fontSize.sm * 1.5,
  },
  stepRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    marginBottom: Spacing.lg,
    gap: Spacing.xs,
  },
  stepItem: { alignItems: 'center', flex: 1 },
  stepDot: {
    width: 28,
    height: 28,
    borderRadius: 14,
    backgroundColor: Colors.glass,
    borderWidth: 1.5,
    borderColor: Colors.border,
    alignItems: 'center',
    justifyContent: 'center',
    marginBottom: 4,
  },
  stepDotActive: { backgroundColor: Colors.primary, borderColor: Colors.primary },
  stepDotDone: { backgroundColor: Colors.success, borderColor: Colors.success },
  stepNum: { fontSize: Typography.fontSize.xs, fontWeight: '700', color: Colors.textSecondary },
  stepNumActive: { color: Colors.white },
  stepLabel: { fontSize: 10, color: Colors.textSecondary, textAlign: 'center' },
  stepLabelActive: { color: Colors.primary, fontWeight: '600' },
  card: {
    backgroundColor: Colors.white,
    borderRadius: Radius.card,
    padding: Spacing.lg,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.07,
    shadowRadius: 8,
    elevation: 3,
    marginBottom: Spacing.md,
  },
  sectionTitle: {
    fontSize: Typography.fontSize.base,
    fontWeight: '700',
    color: Colors.textPrimary,
    marginBottom: Spacing.md,
  },
  label: {
    fontSize: Typography.fontSize.sm,
    fontWeight: '600',
    color: Colors.textSecondary,
    marginBottom: Spacing.xs,
  },
  input: {
    borderWidth: 1.5,
    borderColor: 'rgba(0,0,0,0.12)',
    borderRadius: Radius.md,
    padding: Spacing.md,
    fontSize: Typography.fontSize.base,
    color: Colors.textPrimary,
    backgroundColor: Colors.background,
    minHeight: 44,
  },
  inputError: { borderColor: Colors.error },
  errorText: { fontSize: Typography.fontSize.xs, color: Colors.error, marginTop: 4 },
  uploadBtn: {
    borderWidth: 1.5,
    borderColor: Colors.primary,
    borderStyle: 'dashed',
    borderRadius: Radius.md,
    padding: Spacing.md,
    alignItems: 'center',
    minHeight: 44,
    justifyContent: 'center',
  },
  uploadBtnText: { fontSize: Typography.fontSize.sm, color: Colors.primary, fontWeight: '600' },
  docName: {
    fontSize: Typography.fontSize.xs,
    color: Colors.textSecondary,
    marginTop: Spacing.xs,
  },
  noteBox: {
    backgroundColor: 'rgba(15,95,90,0.08)',
    borderRadius: Radius.sm,
    padding: Spacing.sm,
    marginTop: Spacing.md,
  },
  noteText: { fontSize: Typography.fontSize.xs, color: Colors.primary, lineHeight: 18 },
  reviewRow: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    paddingVertical: Spacing.sm,
    borderBottomWidth: 1,
    borderBottomColor: 'rgba(0,0,0,0.06)',
    gap: Spacing.sm,
  },
  reviewLabel: { fontSize: Typography.fontSize.sm, color: Colors.textSecondary, flex: 1 },
  reviewValue: {
    fontSize: Typography.fontSize.sm,
    color: Colors.textPrimary,
    fontWeight: '600',
    flex: 1,
    textAlign: 'right',
  },
  submitBtn: {
    backgroundColor: Colors.accent,
    borderRadius: Radius.pill,
    paddingVertical: Spacing.md,
    alignItems: 'center',
    marginTop: Spacing.lg,
    minHeight: 52,
    justifyContent: 'center',
  },
  submitBtnDisabled: { opacity: 0.6 },
  submitBtnText: { fontSize: Typography.fontSize.base, fontWeight: '700', color: Colors.white },
  navRow: {
    flexDirection: 'row',
    gap: Spacing.md,
    marginTop: Spacing.sm,
  },
  backBtn: {
    flex: 1,
    borderWidth: 1.5,
    borderColor: Colors.primary,
    borderRadius: Radius.pill,
    paddingVertical: Spacing.md,
    alignItems: 'center',
    minHeight: 52,
    justifyContent: 'center',
  },
  backBtnText: { fontSize: Typography.fontSize.base, fontWeight: '600', color: Colors.primary },
  nextBtn: {
    flex: 2,
    backgroundColor: Colors.primary,
    borderRadius: Radius.pill,
    paddingVertical: Spacing.md,
    alignItems: 'center',
    minHeight: 52,
    justifyContent: 'center',
  },
  nextBtnFull: { flex: 1 },
  nextBtnText: { fontSize: Typography.fontSize.base, fontWeight: '700', color: Colors.white },
  privacyNote: {
    fontSize: Typography.fontSize.sm,
    color: Colors.textSecondary,
    textAlign: 'center',
    marginTop: Spacing.lg,
  },
});
