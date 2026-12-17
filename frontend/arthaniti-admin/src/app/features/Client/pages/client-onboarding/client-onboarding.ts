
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

  // STATE AND CITY
  states: StateResponseDto[] = [];
  cities: CityResponseDto[] = [];

  isLoadingStates = false;
  isLoadingCities = false;

  locationError = '';

  // TENANT STAFF
  assignedUsers: StaffResponseDto[] = [];

  isLoadingAssignedUsers = false;

  // SAVE AND WORKFLOW FLAGS
  isSaving = false;
  isClientSaved = false;
  isLoadingWorkflow = false;
  isWorkflowSaving = false;

  // MESSAGES
  errorMessage = '';
  successMessage = '';

  // CLIENT WORKFLOW
  clientId: number | null = null;
  workflow: ClientWorkflow | null = null;
  workflowNote = '';

  activeSection = 1;

  // CLIENT MODEL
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

  // EMPTY CLIENT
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

  // WORKFLOW PROGRESS
  get progressPercent(): number {
    if (this.workflow) {
      return Number(this.workflow.progressPercent ?? 0);
    }

    return this.clientId ? 20 : 0;
  }

  // ACTIVE WORKFLOW STEP
  get activeStep(): ClientWorkflow['steps'][number] | undefined {
    return this.workflow?.steps.find(
      step => step.status === 'InProgress'
    );
  }

  // LOAD ACTIVE STATES
  loadStates(): void {
    this.isLoadingStates = true;
    this.locationError = '';

    this.stateService.getActive().subscribe({
      next: states => {
        this.states = states.filter(
          state => state.isActive && !state.isDeleted
        );

        this.isLoadingStates = false;
      },
      error: error => {
        console.error('Error loading states:', error);

        this.isLoadingStates = false;
        this.locationError =
          error?.error?.message || 'Unable to load states.';
      }
    });
  }

  // LOAD CURRENT TENANT STAFF
  loadAssignedUsers(): void {
    this.isLoadingAssignedUsers = true;
    this.errorMessage = '';

    this.staffService.getAll().subscribe({
      next: staff => {
        this.assignedUsers = (staff ?? []).filter(
          user => user.isActive && !user.isDeleted
        );

        this.isLoadingAssignedUsers = false;

        console.log('Loaded Staff:', this.assignedUsers);
      },
      error: error => {
        this.isLoadingAssignedUsers = false;
        this.assignedUsers = [];

        console.error('Load Staff Error:', error);

        this.errorMessage =
          error?.error?.message || 'Unable to load staff members.';
      }
    });
  }

  // STATE CHANGE - LOAD CITIES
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
        this.cities = cities.filter(
          city =>
            city.isActive &&
            !city.isDeleted &&
            city.stateId === stateId
        );

        this.isLoadingCities = false;
      },
      error: error => {
        console.error('Error loading cities:', error);

        this.isLoadingCities = false;
        this.locationError =
          error?.error?.message || 'Unable to load cities.';
      }
    });
  }

  // SAVE CLIENT
  saveClient(): void {
    this.errorMessage = '';
    this.successMessage = '';

    // PREVENT DUPLICATE CLIENT CREATION
    if (this.clientId) {
      this.goToSection(2);
      return;
    }

    // PREVENT MULTIPLE API REQUESTS
    if (this.isSaving) {
      return;
    }

    // FILE NUMBER VALIDATION
    if (!this.client.fileNo?.trim()) {
      this.errorMessage = 'Please enter Client File Number.';
      this.activeSection = 1;
      return;
    }

    // CLIENT NAME VALIDATION
    if (!this.client.name?.trim()) {
      this.errorMessage = 'Please enter Client Name.';
      this.activeSection = 1;
      return;
    }

    // CLIENT TYPE VALIDATION
    if (!this.client.clientType) {
      this.errorMessage = 'Please select Client Type.';
      this.activeSection = 1;
      return;
    }

    // STATE VALIDATION
    if (!this.client.stateId || this.client.stateId <= 0) {
      this.errorMessage = 'Please select State.';
      this.activeSection = 1;
      return;
    }

    // CITY VALIDATION
    if (!this.client.cityId || this.client.cityId <= 0) {
      this.errorMessage = 'Please select City.';
      this.activeSection = 1;
      return;
    }

    // CHECK CITY BELONGS TO SELECTED STATE
    const selectedCity = this.cities.find(
      city => city.cityId === this.client.cityId
    );

    if (
      !selectedCity ||
      selectedCity.stateId !== this.client.stateId
    ) {
      this.errorMessage =
        'Please select a valid city for the selected state.';
      this.activeSection = 1;
      return;
    }

    // STAFF VALIDATION
    if (this.client.assignedTo !== undefined &&
        this.client.assignedTo !== null) {

      const selectedStaff = this.assignedUsers.find(
        user => user.staffId === Number(this.client.assignedTo)
      );

      if (!selectedStaff) {
        this.errorMessage = 'Please select a valid staff member.';
        this.activeSection = 1;
        return;
      }
    }

    // PREPARE CLIENT PAYLOAD
   // PREPARE CLIENT PAYLOAD
const payload: CreateClient = {
  ...this.client,
  assignedTo: this.client.assignedTo || undefined
};

    this.isSaving = true;

    console.log('Client Payload:', payload);

    // CREATE CLIENT API
    this.clientService.create(payload).subscribe({
      next: response => {
        this.isSaving = false;

        if (response.success && response.data) {
          this.clientId = response.data.id;
          this.isClientSaved = true;

          this.successMessage =
            response.message || 'Client saved successfully!';

          this.errorMessage = '';

          this.activeSection = 1;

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
          'Unable to create client.';
      }
    });
  }

  // LOAD CLIENT WORKFLOW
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
            response.message ||
            'Unable to load onboarding workflow.';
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

  // WORKFLOW ACTIONS
  runWorkflowAction(
    action: 'verify' | 'approve' | 'reject' | 'reopen'
  ): void {
    if (!this.workflow || this.isWorkflowSaving) {
      return;
    }

    const activeStep = this.activeStep ??
      this.workflow.steps.find(
        step => step.status === 'Rejected'
      );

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
          error?.error?.message ||
          'Unable to update workflow.';
      }
    });
  }

  // CLIENT SIGN OFF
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
            response.message ||
            'Client sign-off completed successfully.';

          this.loadWorkflow();
        } else {
          this.errorMessage =
            response.message || 'Sign-off failed.';
        }
      },
      error: error => {
        this.isWorkflowSaving = false;

        this.errorMessage =
          error?.error?.message ||
          'Unable to complete client sign-off.';
      }
    });
  }

  // SECTION NAVIGATION
  goToSection(section: number): void {
    if (!this.clientId && section > 1) {
      this.errorMessage =
        'Please save client basic information first.';
      return;
    }

    this.activeSection = section;
    this.errorMessage = '';
  }

  // BACK TO CLIENT LIST
  goBack(): void {
    this.router.navigate(['/clients']);
  }
}
