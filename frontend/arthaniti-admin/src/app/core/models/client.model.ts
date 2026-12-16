
export interface Client {
  id: number;
  tenantId?: number;
  fileNo: string;
  name: string;
  clientType: string;
  pan?: string;
  gstin?: string;
  tan?: string;
  cin?: string;
  email?: string;
  phone?: string;
  address?: string;
  stateId?: number;
  cityId?: number;
  cityName?: string;
  stateName?: string;
  groupName?: string;
  groupId?: number;
  assignedTo?: number;
  assignedToName?: string;
  serviceName?: string;
  returnFrequency: string;
  status: string;
  onboardingId?: number;
  stageId?: number;
  currentStage?: string;
  progressPercent?: number;
  onboardingStatus?: string;
  completedAt?: string;
  signedOffAt?: string;
  createdAt?: string;
  createdBy?: string;
  updatedAt?: string;
  updatedBy?: string;
}

export interface CreateClient {
  fileNo: string;
  name: string;
  clientType: string;
  pan?: string;
  gstin?: string;
  tan?: string;
  cin?: string;
  email?: string;
  phone?: string;
  address?: string;
  stateId?: number;
  cityId?: number;
  groupId?: number;
  assignedTo?: number;
  serviceName?: string;
  returnFrequency: string;
  status: string;
}

export interface UpdateClient extends CreateClient {}

export interface ClientWorkflow {
  clientId: number;
  clientName: string;
  status: string;
  progressPercent: number;
  steps: ClientOnboardingStep[];
}

export interface ClientOnboardingStep {
  stepCode: string;
  stepName: string;
  sortOrder: number;
  status: string;
  notes?: string;
  completedAt?: string;
  completedBy?: string;
}
