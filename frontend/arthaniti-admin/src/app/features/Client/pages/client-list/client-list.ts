
import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

import { ApiResponse } from '../../../../core/models/api-response.model';
import {
  Client,
  ClientWorkflow,
  CreateClient
} from '../../../../core/models/client.model';

import { ClientService } from '../../../../core/services/client.service';
import { ClientDialogComponent } from '../client-dialog/client-dialog';

@Component({
  selector: 'app-client-list',
  standalone: true,
  imports: [CommonModule, FormsModule, ClientDialogComponent],
  templateUrl: './client-list.html',
  styleUrl: './client-list.css'
})
export class ClientListComponent implements OnInit {

  clients: Client[] = [];

  isLoading = false;
  isSaving = false;
  showDialog = false;
  isViewMode = false;

  selectedClient: Client | null = null;

  searchText = '';
  selectedClientType = '';
  selectedStatus = '';
  selectedFrequency = '';

  errorMessage = '';
  successMessage = '';

  viewMode: 'all' | 'my' | 'awaiting' = 'all';

  pendingAction: 'delete' | 'signOff' | null = null;
  pendingClient: Client | null = null;

  showWorkflowDialog = false;
  workflowLoading = false;
  workflowSaving = false;

  workflow: ClientWorkflow | null = null;
  workflowNote = '';
  workflowError = '';

  stageId?: number;

  // Staff ID is number
assignedTo?: number;

  page = 1;
  pageSize = 10;

  sortColumn: 'name' | 'fileNo' | 'createdAt' | 'status' = 'createdAt';
  sortDirection: 'asc' | 'desc' = 'desc';

  constructor(
    private clientService: ClientService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadClients();
  }

  loadClients(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.page = 1;

    const request = this.viewMode === 'my'
      ? this.clientService.getMyClients()
      : this.viewMode === 'awaiting'
        ? this.clientService.getAwaitingSignOff()
        : this.clientService.getAll({
            search: this.searchText || undefined,
            stageId: this.stageId,
            assignedTo: this.assignedTo
          });

    request.subscribe({
      next: (response: ApiResponse<Client[]>) => {
        if (response.success) {
          this.clients = response.data ?? [];
        } else {
          this.clients = [];
          this.errorMessage = response.message || 'Unable to load clients.';
        }

        this.isLoading = false;
      },
      error: (error) => {
        this.isLoading = false;
        this.errorMessage =
          error?.error?.message || 'Failed to load clients.';
      }
    });
  }

  get filteredClients(): Client[] {
    const search = this.searchText.trim().toLowerCase();

    const filtered = this.clients.filter(client => {

      const searchMatch =
        !search ||
        [
          client.name,
          client.fileNo,
          client.email,
          client.phone,
          client.cityName
        ].some(value => value?.toLowerCase().includes(search));

      const typeMatch =
        !this.selectedClientType ||
        client.clientType?.toLowerCase() ===
          this.selectedClientType.toLowerCase();

      const statusMatch =
        !this.selectedStatus ||
        client.status?.toLowerCase() ===
          this.selectedStatus.toLowerCase();

      const frequencyMatch =
        !this.selectedFrequency ||
        client.returnFrequency?.toLowerCase() ===
          this.selectedFrequency.toLowerCase();

      const stageMatch =
        this.stageId == null ||
        client.stageId === Number(this.stageId);

      const assignedMatch =
        this.assignedTo == null ||
        client.assignedTo === this.assignedTo;

      return searchMatch &&
        typeMatch &&
        statusMatch &&
        frequencyMatch &&
        stageMatch &&
        assignedMatch;
    });

    return [...filtered].sort((left, right) => {
      const leftValue = this.sortValue(left);
      const rightValue = this.sortValue(right);

      const comparison = String(leftValue).localeCompare(
        String(rightValue),
        undefined,
        { numeric: true, sensitivity: 'base' }
      );

      return this.sortDirection === 'asc'
        ? comparison
        : -comparison;
    });
  }

  get pagedClients(): Client[] {
    const start = (this.page - 1) * this.pageSize;
    return this.filteredClients.slice(start, start + this.pageSize);
  }

  get totalPages(): number {
    return Math.max(
      1,
      Math.ceil(this.filteredClients.length / this.pageSize)
    );
  }

  sortBy(column: 'name' | 'fileNo' | 'createdAt' | 'status'): void {
    if (this.sortColumn === column) {
      this.sortDirection =
        this.sortDirection === 'asc' ? 'desc' : 'asc';
    } else {
      this.sortColumn = column;
      this.sortDirection = 'asc';
    }

    this.page = 1;
  }

  changePage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.page = page;
    }
  }

  private sortValue(client: Client): string | number {
    switch (this.sortColumn) {
      case 'name':
        return client.name ?? '';

      case 'fileNo':
        return client.fileNo ?? '';

      case 'status':
        return client.status ?? '';

      default:
        return client.createdAt
          ? new Date(client.createdAt).getTime()
          : 0;
    }
  }

  openAddDialog(): void {
    this.router.navigate(['/clients/onboarding']);
  }

  openEditDialog(client: Client): void {
    this.selectedClient = { ...client };
    this.isViewMode = false;
    this.errorMessage = '';
    this.showDialog = true;
  }

  openViewDialog(client: Client): void {
    this.selectedClient = { ...client };
    this.isViewMode = true;
    this.errorMessage = '';
    this.showDialog = true;
  }

  closeDialog(): void {
    if (!this.isSaving) {
      this.showDialog = false;
      this.selectedClient = null;
      this.isViewMode = false;
    }
  }

  saveClient(data: CreateClient): void {
    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    const request = this.selectedClient
      ? this.clientService.update(this.selectedClient.id, data)
      : this.clientService.create(data);

    request.subscribe({
      next: (response) => {
        this.isSaving = false;

        if (response.success) {
          this.successMessage = response.message ||
            (this.selectedClient
              ? 'Client updated successfully.'
              : 'Client created successfully.');

          this.showDialog = false;
          this.selectedClient = null;
          this.loadClients();
        } else {
          this.errorMessage = response.message || 'Operation failed.';
        }
      },
      error: (error) => {
        this.isSaving = false;
        this.errorMessage =
          error?.error?.message || 'Unable to save client.';
      }
    });
  }

  deleteClient(client: Client): void {
    this.pendingClient = client;
    this.pendingAction = 'delete';
    this.errorMessage = '';
  }

  confirmDeleteClient(): void {
    const client = this.pendingClient;

    if (!client || this.pendingAction !== 'delete') {
      return;
    }

    this.cancelConfirmation();

    this.clientService.delete(client.id).subscribe({
      next: (response) => {
        if (response.success) {
          this.successMessage =
            response.message || 'Client deleted successfully.';
          this.loadClients();
        } else {
          this.errorMessage = response.message || 'Delete failed.';
        }
      },
      error: (error) => {
        this.errorMessage =
          error?.error?.message || 'Unable to delete client.';
      }
    });
  }

  clearFilters(): void {
    this.searchText = '';
    this.selectedClientType = '';
    this.selectedStatus = '';
    this.selectedFrequency = '';
    this.stageId = undefined;
    this.assignedTo = undefined;
    this.viewMode = 'all';

    this.loadClients();
  }

  setViewMode(mode: 'all' | 'my' | 'awaiting'): void {
    this.viewMode = mode;
    this.loadClients();
  }

  signOffClient(client: Client): void {
    this.pendingClient = client;
    this.pendingAction = 'signOff';
    this.errorMessage = '';
  }

  openWorkflow(client: Client): void {
    this.showWorkflowDialog = true;
    this.workflowLoading = true;
    this.workflow = null;
    this.workflowNote = '';
    this.workflowError = '';

    this.clientService.getWorkflow(client.id).subscribe({
      next: response => {
        this.workflowLoading = false;

        if (response.success && response.data) {
          this.workflow = response.data;
        } else {
          this.workflowError = response.message ||
            'Unable to load the onboarding workflow.';
        }
      },
      error: error => {
        this.workflowLoading = false;
        this.workflowError = error?.error?.message ||
          'Unable to load the onboarding workflow.';
      }
    });
  }

  get activeWorkflowStep(): ClientWorkflow['steps'][number] | undefined {
    return this.workflow?.steps.find(
      step => step.status === 'InProgress'
    );
  }

  runWorkflowAction(
    action: 'verify' | 'approve' | 'reject' | 'reopen'
  ): void {
    const workflow = this.workflow;

    const step = this.activeWorkflowStep ??
      workflow?.steps.find(item => item.status === 'Rejected');

    if (!workflow || !step || this.workflowSaving) {
      return;
    }

    if (action === 'reject' && !this.workflowNote.trim()) {
      this.workflowError = 'Enter a reason before rejecting this step.';
      return;
    }

    this.workflowSaving = true;
    this.workflowError = '';

    const request = action === 'verify'
      ? this.clientService.verify(workflow.clientId, this.workflowNote)
      : action === 'approve'
        ? this.clientService.approve(workflow.clientId, this.workflowNote)
        : action === 'reject'
          ? this.clientService.reject(
              workflow.clientId,
              step.stepCode,
              this.workflowNote
            )
          : this.clientService.reopen(
              workflow.clientId,
              step.stepCode
            );

    request.subscribe({
      next: response => {
        this.workflowSaving = false;

        if (response.success && response.data) {
          this.workflow = response.data;
          this.workflowNote = '';
          this.successMessage = response.message || 'Workflow updated.';
          this.loadClients();
        } else {
          this.workflowError = response.message || 'Workflow action failed.';
        }
      },
      error: error => {
        this.workflowSaving = false;
        this.workflowError = error?.error?.message ||
          'Unable to update the onboarding workflow.';
      }
    });
  }

  closeWorkflow(): void {
    if (!this.workflowSaving) {
      this.showWorkflowDialog = false;
      this.workflow = null;
      this.workflowError = '';
      this.workflowNote = '';
    }
  }

  confirmSignOffClient(): void {
    const client = this.pendingClient;

    if (!client || this.pendingAction !== 'signOff') {
      return;
    }

    this.cancelConfirmation();

    this.clientService.signOff(client.id).subscribe({
      next: (response) => {
        if (response.success) {
          this.successMessage =
            response.message || 'Client signed off successfully.';
          this.loadClients();
        } else {
          this.errorMessage = response.message || 'Sign-off failed.';
        }
      },
      error: (error) => {
        this.errorMessage =
          error?.error?.message || 'Unable to sign off client.';
      }
    });
  }

  cancelConfirmation(): void {
    this.pendingAction = null;
    this.pendingClient = null;
  }

  get activeCount(): number {
    return this.clients.filter(
      client => client.status?.toLowerCase() === 'active'
    ).length;
  }

  get inactiveCount(): number {
    return this.clients.filter(
      client => client.status?.toLowerCase() === 'inactive'
    ).length;
  }

  getFrequencyLabel(frequency?: string): string {
    return frequency || '-';
  }

  getProgress(client: Client): number {
    const progress = Number(client.progressPercent ?? 0);
    return Math.min(100, Math.max(0, progress));
  }
}
