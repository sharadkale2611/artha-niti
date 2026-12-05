export enum SubscriptionFeatureType {
  BooleanFeature = 1,
  NumericLimit = 2,
  Configuration = 3
}

export interface SubscriptionFeature {
  subscriptionFeatureId: number;

  code: string;
  name: string;
  description?: string | null;

  moduleCode: string;
  pluginCode?: string | null;

  featureType: SubscriptionFeatureType;

  unit?: string | null;
  defaultValue?: string | null;

  displayOrder: number;

  isVisible: boolean;
  isSystemFeature: boolean;
  isActive: boolean;

  createdAt: string;
  createdBy?: string | null;

  updatedAt?: string | null;
  updatedBy?: string | null;
}

export interface SubscriptionFeatureCreateDto {
  code: string;
  name: string;
  description?: string | null;

  moduleCode: string;
  pluginCode?: string | null;

  featureType: SubscriptionFeatureType;

  unit?: string | null;
  defaultValue?: string | null;

  displayOrder: number;

  isVisible: boolean;
  isSystemFeature: boolean;
}

export interface SubscriptionFeatureUpdateDto {
  code: string;
  name: string;
  description?: string | null;

  moduleCode: string;
  pluginCode?: string | null;

  featureType: SubscriptionFeatureType;

  unit?: string | null;
  defaultValue?: string | null;

  displayOrder: number;

  isVisible: boolean;
  isActive: boolean;
}

export const SUBSCRIPTION_FEATURE_TYPES = [
  {
    value: SubscriptionFeatureType.BooleanFeature,
    label: 'Boolean'
  },
  {
    value: SubscriptionFeatureType.NumericLimit,
    label: 'Numeric Limit'
  },
  {
    value: SubscriptionFeatureType.Configuration,
    label: 'Configuration'
  }
];