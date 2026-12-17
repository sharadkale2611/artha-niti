
import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import {
  ClientWorkflow,
  CreateClient
} from '../../../../core/models/client.model';

import { ClientService } from '../../../../core/services/client.service';
import { StateResponseDto } from '../../../../core/models/state.model';
import { CityResponseDto } from '../../../../core/models/city.model';
import { StateService } from '../../../../core/services/state.service';
import { CityService } from '../../../../core/services/city.service';
import { StaffService } from '../../../../core/services/staff.service';
import { StaffResponseDto } from '../../../../core/models/staff.model';

@Component({
  selector: 'app-client-onboarding',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './client-onboarding.html',
  styleUrl: './client-onboarding.css'
})
export class ClientOnboarding {

  states: StateResponseDto[] = [];
  cities: CityResponseDto[] = [];

  isLoadingStates = false;
  isLoadingCities = false;
  locationError = '';

  assignedUsers: StaffResponseDto[] = [];
  isLoadingAssignedUsers = false;

  isSaving = false;
  isClientSaved = false;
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
    private router: Router,
    private stateService: StateService,
    private cityService: CityService,
    private staffService: StaffService
  ) {
    this.loadStates();
    this.loadAssignedUsers();
  }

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

  loadStates(): void {
    this.isLoadingStates = true;
    this.locationError = '';

    this.stateService.getActive().subscribe({
      next: states => {
        this.states = (states ?? []).filter(
          state => state.isActive && !state.isDeleted
        );
        this.isLoadingStates = false;
      },
      error: error => {
        console.error('Load States Error:', error);
        this.isLoadingStates = false;
        this.locationError =
          error?.error?.message || 'Unable to load states.';
      }
    });
  }

  loadAssignedUsers(): void {
    this.isLoadingAssignedUsers = true;

    this.staffService.getAll().subscribe({
      next: staff => {
        this.assignedUsers = (staff ?? []).filter(
          user => user.isActive && !user.isDeleted
        );

        this.isLoadingAssignedUsers = false;
        console.log('Loaded Staff:', this.assignedUsers);
      },
      error: error => {
        console.error('Load Staff Error:', error);
        this.assignedUsers = [];
        this.isLoadingAssignedUsers = false;

        this.errorMessage =
          error?.error?.message || 'Unable to load staff members.';
      }
    });
  }

  onStateChange(stateId: number | null): void {
    this.client.stateId = stateId || undefined;
    this.client.cityId = undefined;
    this.cities = [];
    this.locationError = '';

    if (!stateId || stateId <= 0) {
      return;
    }

    this.isLoadingCities = true;

    this.cityService.getByStateId(stateId).subscribe({
      next: cities => {
        this.cities = (cities ?? []).filter(
          city =>
            city.isActive &&
            !city.isDeleted &&
            city.stateId === stateId
        );

        this.isLoadingCities = false;
      },
      error: error => {
        console.error('Load Cities Error:', error);
        this.isLoadingCities = false;

        this.locationError =
          error?.error?.message || 'Unable to load cities.';
      }
    });
  }

  saveClient(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (this.clientId) {
      this.goToSection(2);
      return;
    }

    if (this.isSaving) {
      return;
    }

    if (!this.client.fileNo?.trim()) {
      this.errorMessage = 'Please enter Client File Number.';
      return;
    }

    if (!this.client.name?.trim()) {
      this.errorMessage = 'Please enter Client Name.';
      return;
    }

    if (!this.client.clientType) {
      this.errorMessage = 'Please select Client Type.';
      return;
    }

    if (!this.client.stateId || this.client.stateId <= 0) {
      this.errorMessage = 'Please select State.';
      return;
    }

    if (!this.client.cityId || this.client.cityId <= 0) {
      this.errorMessage = 'Please select City.';
      return;
    }

    const selectedCity = this.cities.find(
      city => city.cityId === Number(this.client.cityId)
    );

    if (
      !selectedCity ||
      selectedCity.stateId !== Number(this.client.stateId)
    ) {
      this.errorMessage =
        'Please select a valid city for the selected state.';
      return;
    }

    if (
      this.client.assignedTo !== undefined &&
      this.client.assignedTo !== null
    ) {
      const selectedStaff = this.assignedUsers.find(
        user => user.staffId === Number(this.client.assignedTo)
      );

      if (!selectedStaff) {
        this.errorMessage = 'Please select a valid staff member.';
        return;
      }
    }

    const payload: CreateClient = {
      ...this.client,
      stateId: Number(this.client.stateId),
      cityId: Number(this.client.cityId),
      groupId: this.client.groupId
        ? Number(this.client.groupId)
        : undefined,
      assignedTo: this.client.assignedTo
        ? Number(this.client.assignedTo)
        : undefined
    };

    this.isSaving = true;

    console.log('Client Payload:', payload);

    this.clientService.create(payload).subscribe({
      next: response => {
        this.isSaving = false;

        console.log('Create Client Response:', response);

        if (response.success && response.data) {

          // API response मधील Client ID मिळवा
          const createdId =
            (response.data as any).id ??
            (response.data as any).clientId;

          if (!createdId) {
            this.errorMessage =
              'Client saved, but Client ID was not returned by the API.';
            return;
          }

          this.clientId = Number(createdId);
          this.isClientSaved = true;

          // Success message
          this.successMessage =
            response.message || 'Client created successfully!';

          this.errorMessage = '';
          this.activeSection = 1;

          // Workflow load
          this.loadWorkflow();

        } else {
          this.errorMessage =
            response.message || 'Unable to create client.';
        }
      },
      error: error => {
        this.isSaving = false;

        console.error('Create Client Error:', error);

        this.errorMessage =
          error?.error?.message ||
          error?.error?.title ||
          'Unable to create client.';
      }
    });
  }

  loadWorkflow(): void {
    if (!this.clientId) {
      return;
    }

    this.isLoadingWorkflow = true;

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

        console.error('Workflow Error:', error);

        this.errorMessage =
          error?.error?.message ||
          'Unable to load onboarding workflow.';
      }
    });
  }

  runWorkflowAction(
    action: 'verify' | 'approve' | 'reject' | 'reopen'
  ): void {
    if (!this.workflow || this.isWorkflowSaving) {
      return;
    }

    const currentStep = this.activeStep ??
      this.workflow.steps.find(
        step => step.status === 'Rejected'
      );

    if (!currentStep) {
      this.errorMessage = 'No active onboarding step found.';
      return;
    }

    if (action === 'reject' && !this.workflowNote.trim()) {
      this.errorMessage = 'Please enter rejection reason.';
      return;
    }

    this.isWorkflowSaving = true;
    this.errorMessage = '';

    const id = this.workflow.clientId;

    const request = action === 'verify'
      ? this.clientService.verify(id, this.workflowNote)
      : action === 'approve'
        ? this.clientService.approve(id, this.workflowNote)
        : action === 'reject'
          ? this.clientService.reject(
              id,
              currentStep.stepCode,
              this.workflowNote
            )
          : this.clientService.reopen(
              id,
              currentStep.stepCode
            );

    request.subscribe({
      next: response => {
        this.isWorkflowSaving = false;

        if (response.success && response.data) {
          this.workflow = response.data;
          this.workflowNote = '';

          this.successMessage =
            response.message || 'Onboarding workflow updated successfully.';

          this.errorMessage = '';
        } else {
          this.errorMessage =
            response.message || 'Workflow action failed.';
        }
      },
      error: error => {
        this.isWorkflowSaving = false;

        console.error('Workflow Action Error:', error);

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

          this.errorMessage = '';
          this.loadWorkflow();
        } else {
          this.errorMessage =
            response.message || 'Sign-off failed.';
        }
      },
      error: error => {
        this.isWorkflowSaving = false;

        this.errorMessage =
          error?.error?.message || 'Unable to complete client sign-off.';
      }
    });
  }

  goToSection(section: number): void {
    if (!this.clientId && section > 1) {
      this.errorMessage =
        'Please save client basic information first.';
      return;
    }

    this.activeSection = section;
    this.errorMessage = '';
  }

  goBack(): void {
    this.router.navigate(['/clients']);
  }
}
