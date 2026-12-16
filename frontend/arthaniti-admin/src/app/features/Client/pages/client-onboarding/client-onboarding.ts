
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import {
  ClientWorkflow,
  CreateClient
} from '../../../../core/models/client.model';

import { ApiResponse } from '../../../../core/models/api-response.model';
import { ClientService } from '../../../../core/services/client.service';

@Component({
  selector: 'app-client-onboarding',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './client-onboarding.html',
  styleUrl: './client-onboarding.css'
})
export class ClientOnboarding {

  isSaving = false;
  isLoadingWorkflow = false;
  isWorkflowSaving = false;

  errorMessage = '';
  successMessage = '';

  clientId: number | null = null;
  workflow: ClientWorkflow | null = null;
  workflowNote = '';

  activeSection = 1;

  client: CreateClient = this.emptyClient();

  constructor(
    private clientService: ClientService,
    private router: Router
  ) {}

  private emptyClient(): CreateClient {
    return {
      fileNo: '',
      name: '',
      clientType: 'Individual',
      pan: '',
      gstin: '',
      tan: '',
      cin: '',
      email: '',
      phone: '',
      address: '',
      stateId: undefined,
      cityId: undefined,
      groupId: undefined,
      assignedTo: undefined,
      serviceName: '',
      returnFrequency: 'Monthly',
      status: 'Active'
    };
  }

  get progressPercent(): number {
    if (this.workflow) {
      return Number(this.workflow.progressPercent ?? 0);
    }

    return this.clientId ? 20 : 0;
  }

  get activeStep(): ClientWorkflow['steps'][number] | undefined {
    return this.workflow?.steps.find(
      step => step.status === 'InProgress'
    );
  }

  saveClient(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.client.fileNo.trim()) {
      this.errorMessage = 'Please enter Client File Number.';
      this.activeSection = 1;
      return;
    }

    if (!this.client.name.trim()) {
      this.errorMessage = 'Please enter Client Name.';
      this.activeSection = 1;
      return;
    }

    if (!this.client.clientType) {
      this.errorMessage = 'Please select Client Type.';
      this.activeSection = 1;
      return;
    }

    if (this.isSaving) {
      return;
    }

    this.isSaving = true;

    this.clientService.create(this.client).subscribe({
      next: response => {
        this.isSaving = false;

        if (response.success && response.data) {
          this.clientId = response.data.id;

          this.successMessage =
            response.message || 'Client created successfully.';

          this.loadWorkflow();
          this.activeSection = 2;
        } else {
          this.errorMessage =
            response.message || 'Unable to create client.';
        }
      },
      error: error => {
        this.isSaving = false;
        this.errorMessage =
          error?.error?.message || 'Unable to create client.';
      }
    });
  }

  loadWorkflow(): void {
    if (!this.clientId) {
      return;
    }

    this.isLoadingWorkflow = true;
    this.errorMessage = '';

    this.clientService.getWorkflow(this.clientId).subscribe({
      next: response => {
        this.isLoadingWorkflow = false;

        if (response.success && response.data) {
          this.workflow = response.data;
        } else {
          this.errorMessage =
            response.message || 'Unable to load onboarding workflow.';
        }
      },
      error: error => {
        this.isLoadingWorkflow = false;
        this.errorMessage =
          error?.error?.message || 'Unable to load onboarding workflow.';
      }
    });
  }

  runWorkflowAction(
    action: 'verify' | 'approve' | 'reject' | 'reopen'
  ): void {
    if (!this.workflow || this.isWorkflowSaving) {
      return;
    }

    const activeStep = this.activeStep ??
      this.workflow.steps.find(step => step.status === 'Rejected');

    if (!activeStep) {
      this.errorMessage = 'No active onboarding step found.';
      return;
    }

    if (action === 'reject' && !this.workflowNote.trim()) {
      this.errorMessage = 'Please enter rejection reason.';
      return;
    }

    this.isWorkflowSaving = true;
    this.errorMessage = '';

    const clientId = this.workflow.clientId;

    const request = action === 'verify'
      ? this.clientService.verify(clientId, this.workflowNote)
      : action === 'approve'
        ? this.clientService.approve(clientId, this.workflowNote)
        : action === 'reject'
          ? this.clientService.reject(
              clientId,
              activeStep.stepCode,
              this.workflowNote
            )
          : this.clientService.reopen(
              clientId,
              activeStep.stepCode
            );

    request.subscribe({
      next: response => {
        this.isWorkflowSaving = false;

        if (response.success && response.data) {
          this.workflow = response.data;
          this.workflowNote = '';
          this.successMessage =
            response.message || 'Onboarding workflow updated.';
        } else {
          this.errorMessage =
            response.message || 'Workflow action failed.';
        }
      },
      error: error => {
        this.isWorkflowSaving = false;
        this.errorMessage =
          error?.error?.message || 'Unable to update workflow.';
      }
    });
  }

  signOffClient(): void {
    if (!this.clientId || this.isWorkflowSaving) {
      return;
    }

    if (!confirm('Are you sure you want to complete client sign-off?')) {
      return;
    }

    this.isWorkflowSaving = true;
    this.errorMessage = '';

    this.clientService.signOff(this.clientId).subscribe({
      next: response => {
        this.isWorkflowSaving = false;

        if (response.success) {
          this.successMessage =
            response.message || 'Client sign-off completed successfully.';

          this.loadWorkflow();
        } else {
          this.errorMessage =
            response.message || 'Sign-off failed.';
        }
      },
      error: error => {
        this.isWorkflowSaving = false;
        this.errorMessage =
          error?.error?.message || 'Unable to complete sign-off.';
      }
    });
  }

  goToSection(section: number): void {
    if (!this.clientId && section > 1) {
      this.errorMessage = 'Please save client basic information first.';
      return;
    }

    this.activeSection = section;
    this.errorMessage = '';
  }

  goBack(): void {
    this.router.navigate(['/clients']);
  }
}
