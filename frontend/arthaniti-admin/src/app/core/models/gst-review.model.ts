export type GSTReviewLevel = 'Self' | 'FirstLevel' | 'SecondLevel' | 'Final';
export type GSTReviewDecision = 'Pending' | 'Approved' | 'Rejected' | 'ChangesRequested';

export interface GSTReview {
  gstReviewId: number;
  tenantId: number;
  clientId: number;
  clientName?: string;
  gstReturnId: number;
  gstReturn?: string;
  returnPeriod?: string;
  reviewLevel: GSTReviewLevel;
  reviewerId?: number | null;
  reviewerName?: string;
  decision: GSTReviewDecision;
  comments?: string | null;
  assignedAt: string;
  dueDate?: string | null;
  reviewedAt?: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  createdBy?: string | null;
  updatedAt?: string | null;
  updatedBy?: string | null;
}

export interface GSTReviewRequest {
  clientId: number;
  gstReturnId: number;
  reviewLevel: GSTReviewLevel;
  reviewerId?: number | null;
  decision: GSTReviewDecision;
  comments?: string | null;
  assignedAt?: string | null;
  dueDate?: string | null;
  reviewedAt?: string | null;
  isActive: boolean;
}

export type GSTReviewResponse = GSTReview;
