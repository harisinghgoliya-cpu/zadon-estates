import React, { useState } from 'react';
import {
  View,
  Text,
  TextInput,
  TouchableOpacity,
  StyleSheet,
  ScrollView,
  KeyboardAvoidingView,
  Platform,
  Alert,
  Image,
} from 'react-native';
import * as ImagePicker from 'expo-image-picker';
import { useTranslation } from 'react-i18next';
import { router } from 'expo-router';
import { Colors, Typography, Spacing, Radius } from '../../src/constants/tokens';
import { useCreateListing, useSubmitForReview } from '../../src/api/listings';
import { apiClient } from '../../src/api/client';
import { rupeesToPaise, formatPrice } from '../../src/lib/price';

const MAX_PHOTOS = 20;

type ListingType = 'Plot' | 'Flat' | 'House' | 'Land';
type AreaUnit = 'SqMetres' | 'SqFt' | 'Gaj' | 'Bigha' | 'Biswa' | 'Acre';

const LISTING_TYPES: ListingType[] = ['Plot', 'Flat', 'House', 'Land'];
const AREA_UNITS: AreaUnit[] = ['Gaj', 'SqFt', 'Bigha', 'Biswa', 'SqMetres', 'Acre'];

// PLACEHOLDER: Replace with actual Sikar city UUID from master data API
const SIKAR_CITY_ID = '00000000-0000-0000-0000-000000000001';
const SIKAR_DEFAULT_LOCALITY_ID = '00000000-0000-0000-0000-000000000002';

const TYPE_I18N_KEYS: Record<ListingType, string> = {
  Plot: 'listings.type_plot',
  Flat: 'listings.type_flat',
  House: 'listings.type_house',
  Land: 'listings.type_land',
};

export default function PostListingScreen() {
  const { t } = useTranslation();
  const [step, setStep] = useState(0);

  // Step 1
  const [type, setType] = useState<ListingType | null>(null);
  const [title, setTitle] = useState('');
  const [priceRupees, setPriceRupees] = useState('');

  // Step 2
  const [description, setDescription] = useState('');
  const [areaValue, setAreaValue] = useState('');
  const [areaUnit, setAreaUnit] = useState<AreaUnit>('Gaj');

  const [errors, setErrors] = useState<Record<string, string>>({});
  const [listingId, setListingId] = useState<string | null>(null);

  // Step 2: photos (local URIs before upload)
  const [photos, setPhotos] = useState<string[]>([]);
  const [isUploading, setIsUploading] = useState(false);

  const { mutate: createListing, isPending: isCreating } = useCreateListing();
  const { mutate: submitForReview, isPending: isSubmitting } = useSubmitForReview();

  const pickPhotos = async () => {
    const perm = await ImagePicker.requestMediaLibraryPermissionsAsync();
    if (!perm.granted) {
      Alert.alert(t('listings.permission_needed'), t('listings.photo_permission_hint'));
      return;
    }
    const result = await ImagePicker.launchImageLibraryAsync({
      mediaTypes: ImagePicker.MediaTypeOptions.Images,
      allowsMultipleSelection: true,
      quality: 0.8,
      selectionLimit: MAX_PHOTOS,
    });
    if (!result.canceled) {
      setPhotos(prev => [...prev, ...result.assets.map(a => a.uri)].slice(0, MAX_PHOTOS));
    }
  };

  const takePhoto = async () => {
    const perm = await ImagePicker.requestCameraPermissionsAsync();
    if (!perm.granted) {
      Alert.alert(t('listings.permission_needed'), t('listings.camera_permission_hint'));
      return;
    }
    const result = await ImagePicker.launchCameraAsync({ quality: 0.8 });
    if (!result.canceled) {
      setPhotos(prev => [...prev, result.assets[0].uri].slice(0, MAX_PHOTOS));
    }
  };

  const removePhoto = (uri: string) => setPhotos(prev => prev.filter(p => p !== uri));

  // Upload each local photo to the listing via multipart (GEN-SEC-04: server returns signed URLs)
  const uploadPhotos = async (id: string) => {
    for (let i = 0; i < photos.length; i++) {
      const formData = new FormData();
      formData.append('photo', {
        uri: photos[i],
        name: `photo_${i}.jpg`,
        type: 'image/jpeg',
      } as unknown as Blob);
      formData.append('sortOrder', String(i));
      await apiClient.post(`/listings/${id}/photos`, formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      });
    }
  };

  const validateStep1 = (): boolean => {
    const e: Record<string, string> = {};
    if (!type) e.type = 'Select property type';
    if (title.trim().length < 10) e.title = 'Title must be at least 10 characters';
    if (title.trim().length > 100) e.title = 'Title must be at most 100 characters';
    const price = parseFloat(priceRupees.replace(/,/g, ''));
    if (!price || price <= 0) e.price = 'Enter a valid price';
    setErrors(e);
    return Object.keys(e).length === 0;
  };

  const validateStep2 = (): boolean => {
    const e: Record<string, string> = {};
    if (description.trim().length < 50) e.description = 'Description must be at least 50 characters';
    if (description.trim().length > 2000) e.description = 'Description must be at most 2000 characters';
    const area = parseFloat(areaValue);
    if (!area || area <= 0) e.area = 'Enter a valid area';
    setErrors(e);
    return Object.keys(e).length === 0;
  };

  const handleNext = () => {
    if (step === 0 && !validateStep1()) return;
    if (step === 1) {
      if (!validateStep2()) return;
      const price = parseFloat(priceRupees.replace(/,/g, ''));
      createListing(
        {
          cityId: SIKAR_CITY_ID,
          localityId: SIKAR_DEFAULT_LOCALITY_ID,
          type: type!,
          title: title.trim(),
          description: description.trim(),
          priceInPaise: rupeesToPaise(price),
          originalAreaValue: parseFloat(areaValue),
          originalAreaUnit: areaUnit,
        },
        {
          onSuccess: (data) => {
            setListingId(data.id);
            setStep(2);
          },
          onError: () => Alert.alert('Error', 'Could not create listing. Please try again.'),
        }
      );
      return;
    }
    setStep(s => s + 1);
  };

  const handleSubmitForReview = async () => {
    if (!listingId) return;
    if (photos.length < 3) {
      Alert.alert(t('listings.photos_needed'), t('listings.photos_min_hint'));
      return;
    }
    try {
      setIsUploading(true);
      await uploadPhotos(listingId);
    } catch {
      setIsUploading(false);
      Alert.alert('Error', 'Could not upload photos. Please try again.');
      return;
    }
    setIsUploading(false);
    submitForReview(listingId, {
      onSuccess: () => {
        Alert.alert(t('listings.submitted'), '', [
          { text: 'OK', onPress: () => router.replace(`/listing/${listingId}` as never) },
        ]);
      },
      onError: (err: unknown) => {
        const axiosErr = err as { response?: { data?: { code?: string } } };
        const code = axiosErr?.response?.data?.code;
        if (code === 'LST_INSUFFICIENT_PHOTOS') {
          Alert.alert(t('listings.photos_needed'), t('listings.photos_min_hint'));
        } else {
          Alert.alert('Error', 'Could not submit. Please try again.');
        }
      },
    });
  };

  const steps = [
    t('listings.step_basic'),
    t('listings.step_details'),
    t('listings.step_photos'),
  ];

  return (
    <KeyboardAvoidingView
      style={styles.container}
      behavior={Platform.OS === 'ios' ? 'padding' : 'height'}
    >
      {/* Step indicator */}
      <View style={styles.stepBar} accessibilityRole="tablist">
        {steps.map((s, i) => (
          <View
            key={i}
            style={[styles.stepDot, i === step && styles.stepDotActive]}
            accessibilityRole="tab"
            accessibilityState={{ selected: i === step }}
            accessibilityLabel={s}
          >
            <Text style={[styles.stepText, i === step && styles.stepTextActive]}>{s}</Text>
          </View>
        ))}
      </View>

      <ScrollView
        contentContainerStyle={styles.scroll}
        keyboardShouldPersistTaps="handled"
      >
        {/* ── Step 0: Basic Info ── */}
        {step === 0 && (
          <View style={styles.section}>
            <Text style={styles.sectionTitle}>{t('listings.step_basic')}</Text>

            {/* Property type */}
            <Text style={styles.label}>{t('listings.type_label')}</Text>
            <View style={styles.typeGrid}>
              {LISTING_TYPES.map(lt => (
                <TouchableOpacity
                  key={lt}
                  style={[styles.typeBtn, type === lt && styles.typeBtnActive]}
                  onPress={() => {
                    setType(lt);
                    setErrors(e => ({ ...e, type: '' }));
                  }}
                  accessibilityRole="radio"
                  accessibilityState={{ checked: type === lt }}
                  accessibilityLabel={t(TYPE_I18N_KEYS[lt])}
                >
                  <Text style={[styles.typeBtnText, type === lt && styles.typeBtnTextActive]}>
                    {t(TYPE_I18N_KEYS[lt])}
                  </Text>
                </TouchableOpacity>
              ))}
            </View>
            {!!errors.type && <Text style={styles.error}>{errors.type}</Text>}

            {/* Title */}
            <Text style={styles.label}>{t('listings.title_label')}</Text>
            <TextInput
              style={[styles.input, !!errors.title && styles.inputError]}
              value={title}
              onChangeText={v => {
                setTitle(v);
                setErrors(e => ({ ...e, title: '' }));
              }}
              placeholder={t('listings.title_placeholder')}
              placeholderTextColor={Colors.textSecondary}
              maxLength={100}
              accessibilityLabel={t('listings.title_label')}
            />
            <Text style={styles.charCount}>{title.length}/100</Text>
            {!!errors.title && <Text style={styles.error}>{errors.title}</Text>}

            {/* Price */}
            <Text style={styles.label}>{t('listings.price_label')}</Text>
            <TextInput
              style={[styles.input, !!errors.price && styles.inputError]}
              value={priceRupees}
              onChangeText={v => {
                setPriceRupees(v);
                setErrors(e => ({ ...e, price: '' }));
              }}
              placeholder={t('listings.price_placeholder')}
              placeholderTextColor={Colors.textSecondary}
              keyboardType="numeric"
              accessibilityLabel={t('listings.price_label')}
            />
            {!!priceRupees && !isNaN(parseFloat(priceRupees.replace(/,/g, ''))) && (
              <Text style={styles.pricePreview}>
                {formatPrice(rupeesToPaise(parseFloat(priceRupees.replace(/,/g, ''))))}
              </Text>
            )}
            {!!errors.price && <Text style={styles.error}>{errors.price}</Text>}
          </View>
        )}

        {/* ── Step 1: Details ── */}
        {step === 1 && (
          <View style={styles.section}>
            <Text style={styles.sectionTitle}>{t('listings.step_details')}</Text>

            <Text style={styles.label}>{t('listings.description_label')}</Text>
            <TextInput
              style={[styles.input, styles.textArea, !!errors.description && styles.inputError]}
              value={description}
              onChangeText={v => {
                setDescription(v);
                setErrors(e => ({ ...e, description: '' }));
              }}
              placeholder={t('listings.description_placeholder')}
              placeholderTextColor={Colors.textSecondary}
              multiline
              numberOfLines={5}
              maxLength={2000}
              accessibilityLabel={t('listings.description_label')}
            />
            <Text style={styles.charCount}>{description.length}/2000</Text>
            {!!errors.description && <Text style={styles.error}>{errors.description}</Text>}

            <Text style={styles.label}>{t('listings.area_label')}</Text>
            <View style={styles.areaRow}>
              <TextInput
                style={[
                  styles.input,
                  styles.areaInput,
                  !!errors.area && styles.inputError,
                ]}
                value={areaValue}
                onChangeText={v => {
                  setAreaValue(v);
                  setErrors(e => ({ ...e, area: '' }));
                }}
                placeholder={t('listings.area_value_placeholder')}
                placeholderTextColor={Colors.textSecondary}
                keyboardType="decimal-pad"
                accessibilityLabel={t('listings.area_label')}
              />
              <ScrollView
                horizontal
                showsHorizontalScrollIndicator={false}
                style={styles.unitScroll}
                contentContainerStyle={styles.unitScrollContent}
              >
                {AREA_UNITS.map(u => (
                  <TouchableOpacity
                    key={u}
                    style={[styles.unitBtn, areaUnit === u && styles.unitBtnActive]}
                    onPress={() => setAreaUnit(u)}
                    accessibilityRole="radio"
                    accessibilityState={{ checked: areaUnit === u }}
                    accessibilityLabel={u}
                  >
                    <Text style={[styles.unitBtnText, areaUnit === u && styles.unitBtnTextActive]}>
                      {u}
                    </Text>
                  </TouchableOpacity>
                ))}
              </ScrollView>
            </View>
            {!!errors.area && <Text style={styles.error}>{errors.area}</Text>}
          </View>
        )}

        {/* ── Step 2: Photos ── */}
        {step === 2 && (
          <View style={styles.section}>
            <Text style={styles.sectionTitle}>{t('listings.step_photos')}</Text>
            <Text style={styles.subtitle}>{t('listings.photos_label')}</Text>

            {/* Selected photo thumbnails */}
            {photos.length > 0 && (
              <ScrollView horizontal showsHorizontalScrollIndicator={false} style={styles.thumbRow}>
                {photos.map(uri => (
                  <View key={uri} style={styles.thumbWrap}>
                    <Image source={{ uri }} style={styles.thumb} accessibilityLabel="Listing photo" />
                    <TouchableOpacity
                      style={styles.thumbRemove}
                      onPress={() => removePhoto(uri)}
                      accessibilityRole="button"
                      accessibilityLabel={t('listings.remove_photo')}
                    >
                      <Text style={styles.thumbRemoveText}>✕</Text>
                    </TouchableOpacity>
                  </View>
                ))}
              </ScrollView>
            )}

            {/* Add / capture buttons */}
            <View style={styles.photoActions}>
              <TouchableOpacity
                style={styles.photoActionBtn}
                onPress={pickPhotos}
                disabled={photos.length >= MAX_PHOTOS}
                accessibilityRole="button"
                accessibilityLabel={t('listings.add_photo')}
              >
                <Text style={styles.photoActionIcon}>🖼️</Text>
                <Text style={styles.photoActionLabel}>{t('listings.add_photo')}</Text>
              </TouchableOpacity>
              <TouchableOpacity
                style={styles.photoActionBtn}
                onPress={takePhoto}
                disabled={photos.length >= MAX_PHOTOS}
                accessibilityRole="button"
                accessibilityLabel={t('listings.take_photo')}
              >
                <Text style={styles.photoActionIcon}>📷</Text>
                <Text style={styles.photoActionLabel}>{t('listings.take_photo')}</Text>
              </TouchableOpacity>
            </View>

            <Text style={styles.photoNote}>
              {t('listings.photos_min_hint')} ({photos.length}/{MAX_PHOTOS})
            </Text>

            <TouchableOpacity
              style={[styles.btn, (isSubmitting || isUploading || photos.length < 3) && styles.btnDisabled]}
              onPress={handleSubmitForReview}
              disabled={isSubmitting || isUploading || photos.length < 3}
              accessibilityRole="button"
              accessibilityLabel={t('listings.submit_review')}
              accessibilityState={{ disabled: isSubmitting || isUploading || photos.length < 3 }}
            >
              <Text style={styles.btnText}>
                {isUploading ? t('listings.uploading') : isSubmitting ? '…' : t('listings.submit_review')}
              </Text>
            </TouchableOpacity>
          </View>
        )}
      </ScrollView>

      {/* Navigation row */}
      <View style={styles.navRow}>
        {step > 0 && (
          <TouchableOpacity
            style={styles.backBtn}
            onPress={() => setStep(s => s - 1)}
            accessibilityRole="button"
            accessibilityLabel={t('listings.back')}
          >
            <Text style={styles.backBtnText}>{t('listings.back')}</Text>
          </TouchableOpacity>
        )}
        {step < 2 && (
          <TouchableOpacity
            style={[styles.nextBtn, isCreating && styles.btnDisabled]}
            onPress={handleNext}
            disabled={isCreating}
            accessibilityRole="button"
            accessibilityLabel={t('listings.next')}
            accessibilityState={{ disabled: isCreating }}
          >
            <Text style={styles.btnText}>{isCreating ? '…' : t('listings.next')}</Text>
          </TouchableOpacity>
        )}
      </View>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: Colors.background,
  },
  stepBar: {
    flexDirection: 'row',
    paddingHorizontal: Spacing.lg,
    paddingTop: Spacing.md,
    gap: Spacing.sm,
  },
  stepDot: {
    flex: 1,
    paddingVertical: Spacing.xs,
    borderRadius: Radius.sm,
    backgroundColor: 'rgba(0,0,0,0.06)',
    alignItems: 'center',
  },
  stepDotActive: {
    backgroundColor: Colors.primary,
  },
  stepText: {
    fontSize: Typography.fontSize.xs,
    color: Colors.textSecondary,
    fontWeight: '500',
  },
  stepTextActive: {
    color: Colors.white,
    fontWeight: '700',
  },
  scroll: {
    padding: Spacing.lg,
    flexGrow: 1,
  },
  section: {
    gap: Spacing.sm,
  },
  sectionTitle: {
    fontSize: Typography.fontSize.lg,
    fontWeight: '700',
    color: Colors.textPrimary,
    marginBottom: Spacing.sm,
  },
  subtitle: {
    fontSize: Typography.fontSize.sm,
    color: Colors.textSecondary,
  },
  label: {
    fontSize: Typography.fontSize.sm,
    fontWeight: '600',
    color: Colors.textSecondary,
  },
  input: {
    borderWidth: 1,
    borderColor: 'rgba(0,0,0,0.12)',
    borderRadius: Radius.sm,
    padding: Spacing.md,
    fontSize: Typography.fontSize.base,
    color: Colors.textPrimary,
    minHeight: 44,
    backgroundColor: Colors.white,
  },
  inputError: {
    borderColor: Colors.error,
  },
  textArea: {
    minHeight: 120,
    textAlignVertical: 'top',
  },
  error: {
    color: Colors.error,
    fontSize: Typography.fontSize.xs,
  },
  charCount: {
    fontSize: Typography.fontSize.xs,
    color: Colors.textSecondary,
    textAlign: 'right',
  },
  pricePreview: {
    fontSize: Typography.fontSize.base,
    fontWeight: '700',
    color: Colors.primary,
  },
  typeGrid: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: Spacing.xs,
  },
  typeBtn: {
    paddingHorizontal: Spacing.md,
    paddingVertical: Spacing.sm,
    borderRadius: Radius.pill,
    borderWidth: 1.5,
    borderColor: Colors.primary,
    minHeight: 44,
    justifyContent: 'center',
  },
  typeBtnActive: {
    backgroundColor: Colors.primary,
  },
  typeBtnText: {
    color: Colors.primary,
    fontWeight: '600',
    fontSize: Typography.fontSize.sm,
  },
  typeBtnTextActive: {
    color: Colors.white,
  },
  areaRow: {
    flexDirection: 'row',
    alignItems: 'flex-start',
    gap: Spacing.sm,
  },
  areaInput: {
    flex: 1,
  },
  unitScroll: {
    flexShrink: 1,
  },
  unitScrollContent: {
    alignItems: 'center',
    gap: Spacing.xs,
  },
  unitBtn: {
    paddingHorizontal: Spacing.sm,
    paddingVertical: Spacing.sm,
    borderRadius: Radius.pill,
    borderWidth: 1,
    borderColor: 'rgba(0,0,0,0.12)',
    minHeight: 44,
    justifyContent: 'center',
  },
  unitBtnActive: {
    borderColor: Colors.primary,
    backgroundColor: Colors.primary,
  },
  unitBtnText: {
    color: Colors.textSecondary,
    fontSize: Typography.fontSize.xs,
  },
  unitBtnTextActive: {
    color: Colors.white,
  },
  photoPlaceholder: {
    borderWidth: 2,
    borderColor: 'rgba(0,0,0,0.12)',
    borderStyle: 'dashed',
    borderRadius: Radius.card,
    padding: Spacing.xl,
    alignItems: 'center',
    gap: Spacing.sm,
  },
  photoPlaceholderIcon: {
    fontSize: 40,
  },
  photoPlaceholderLabel: {
    fontSize: Typography.fontSize.base,
    color: Colors.primary,
    fontWeight: '600',
  },
  photoNote: {
    fontSize: Typography.fontSize.xs,
    color: Colors.textSecondary,
    textAlign: 'center',
    marginTop: Spacing.sm,
    marginBottom: Spacing.md,
  },
  thumbRow: {
    flexDirection: 'row',
    marginBottom: Spacing.md,
  },
  thumbWrap: {
    marginRight: Spacing.sm,
    position: 'relative',
  },
  thumb: {
    width: 80,
    height: 80,
    borderRadius: Radius.sm,
    backgroundColor: 'rgba(0,0,0,0.05)',
  },
  thumbRemove: {
    position: 'absolute',
    top: -6,
    right: -6,
    width: 22,
    height: 22,
    borderRadius: 11,
    backgroundColor: '#DC2626',
    alignItems: 'center',
    justifyContent: 'center',
  },
  thumbRemoveText: {
    color: '#fff',
    fontSize: 12,
    fontWeight: '700',
  },
  photoActions: {
    flexDirection: 'row',
    gap: Spacing.sm,
  },
  photoActionBtn: {
    flex: 1,
    borderWidth: 2,
    borderColor: 'rgba(0,0,0,0.12)',
    borderStyle: 'dashed',
    borderRadius: Radius.card,
    padding: Spacing.lg,
    alignItems: 'center',
    gap: Spacing.xs,
    minHeight: 44,
  },
  photoActionIcon: {
    fontSize: 28,
  },
  photoActionLabel: {
    fontSize: Typography.fontSize.sm,
    color: Colors.primary,
    fontWeight: '600',
  },
  navRow: {
    flexDirection: 'row',
    padding: Spacing.lg,
    gap: Spacing.sm,
    borderTopWidth: 1,
    borderTopColor: 'rgba(0,0,0,0.06)',
  },
  backBtn: {
    flex: 1,
    padding: Spacing.md,
    borderRadius: Radius.pill,
    borderWidth: 1.5,
    borderColor: Colors.primary,
    alignItems: 'center',
    minHeight: 44,
    justifyContent: 'center',
  },
  backBtnText: {
    color: Colors.primary,
    fontWeight: '600',
    fontSize: Typography.fontSize.base,
  },
  nextBtn: {
    flex: 2,
    padding: Spacing.md,
    borderRadius: Radius.pill,
    backgroundColor: Colors.primary,
    alignItems: 'center',
    minHeight: 44,
    justifyContent: 'center',
  },
  btn: {
    padding: Spacing.md,
    borderRadius: Radius.pill,
    backgroundColor: Colors.primary,
    alignItems: 'center',
    minHeight: 44,
    justifyContent: 'center',
  },
  btnDisabled: {
    opacity: 0.4,
  },
  btnText: {
    color: Colors.white,
    fontWeight: '700',
    fontSize: Typography.fontSize.base,
  },
});
