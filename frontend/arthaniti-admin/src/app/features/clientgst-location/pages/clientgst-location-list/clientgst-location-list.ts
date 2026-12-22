
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';

import { finalize, timeout } from 'rxjs';

import { ClientGSTLocationService } from '../../../../core/services/clientgst-location.service';
import { ClientGSTLocation } from '../../../../core/models/clientgst-location.model';

import { ClientGSTLocationDialogComponent } from '../clientgst-location-dialog/clientgst-location-dialog';

@Component({
  selector: 'app-client-gst-location-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterModule,
    ClientGSTLocationDialogComponent
  ],
  templateUrl: './clientgst-location-list.html',
  styleUrls: ['./clientgst-location-list.css']
})
export class ClientGSTLocationListComponent implements OnInit {

  gstLocations: ClientGSTLocation[] = [];
  filteredLocations: ClientGSTLocation[] = [];

  // Dialog properties
  showDialog = false;
  selectedLocation: ClientGSTLocation | null = null;

  searchText = '';
  isLoading = false;
  errorMessage = '';

  currentPage = 1;
  pageSize = 10;

  constructor(
    private gstLocationService: ClientGSTLocationService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadGSTLocations();
  }

  // Open Add Dialog
  openAddDialog(): void {
    this.selectedLocation = null;
    this.showDialog = true;
  }

  // Open Edit Dialog
  openEditDialog(location: ClientGSTLocation): void {
    this.selectedLocation = { ...location };
    this.showDialog = true;
  }

  // Close Dialog
  closeDialog(): void {
    this.showDialog = false;
    this.selectedLocation = null;
  }

  // Load all GST locations
  loadGSTLocations(): void {

    this.isLoading = true;
    this.errorMessage = '';

    this.gstLocationService.getAll()
      .pipe(
        timeout(15000),
        finalize(() => {
          this.isLoading = false;
          this.cdr.detectChanges();
        })
      )
      .subscribe({

        next: (response: any) => {

          console.log('GST Locations API Response:', response);

          const result =
            response?.data ??
            response?.Data ??
            response?.result ??
            response?.items ??
            response;

          this.gstLocations = Array.isArray(result)
            ? result
            : [];

          this.applySearch();
        },

        error: (error) => {

          console.error('Error loading GST locations:', error);

          this.gstLocations = [];
          this.filteredLocations = [];

          if (error?.name === 'TimeoutError') {
            this.errorMessage =
              'Request timed out. Please check your API connection and try again.';
          } else {
            this.errorMessage =
              error?.error?.message ||
              'Unable to load GST locations. Please try again.';
          }

          this.cdr.detectChanges();
        }
      });
  }

  // Total GST locations
  get totalCount(): number {
    return this.gstLocations.length;
  }

  // Active GST locations
  get activeCount(): number {
    return this.gstLocations.filter(
      location => location.isActive
    ).length;
  }

  // Primary GST locations
  get primaryCount(): number {
    return this.gstLocations.filter(
      location => location.isPrimary
    ).length;
  }

  // Search GST locations
  applySearch(): void {

    const search = this.searchText.trim().toLowerCase();

    if (!search) {
      this.filteredLocations = [...this.gstLocations];
    } else {
      this.filteredLocations = this.gstLocations.filter(location =>
        location.locationName?.toLowerCase().includes(search) ||
        location.locationCode?.toLowerCase().includes(search) ||
        location.clientId?.toString().includes(search) ||
        location.cityName?.toLowerCase().includes(search) ||
        location.stateName?.toLowerCase().includes(search) ||
        location.pincode?.toLowerCase().includes(search) ||
        location.addressLine1?.toLowerCase().includes(search)
      );
    }

    this.currentPage = 1;
  }

  // Clear search
  clearSearch(): void {
    this.searchText = '';
    this.applySearch();
  }

  // Refresh list
  refresh(): void {
    this.searchText = '';
    this.loadGSTLocations();
  }

  // Delete GST location
  deleteLocation(id: number): void {

    const confirmed = window.confirm(
      'Are you sure you want to delete this GST location?'
    );

    if (!confirmed) {
      return;
    }

    this.gstLocationService.delete(id).subscribe({

      next: (response: any) => {

        if (response?.success === false) {
          alert(response.message || 'Unable to delete GST location.');
          return;
        }

        alert(
          response?.message ||
          'GST location deleted successfully.'
        );

        this.loadGSTLocations();
      },

      error: (error) => {

        console.error('Error deleting GST location:', error);

        alert(
          error?.error?.message ||
          'Unable to delete GST location.'
        );
      }
    });
  }

  // Total pages
  get totalPages(): number {
    return Math.ceil(
      this.filteredLocations.length / this.pageSize
    );
  }

  // Paginated GST locations
  get paginatedLocations(): ClientGSTLocation[] {

    const startIndex = (this.currentPage - 1) * this.pageSize;

    return this.filteredLocations.slice(
      startIndex,
      startIndex + this.pageSize
    );
  }

  // Starting record number
  get startRecord(): number {
    return this.filteredLocations.length === 0
      ? 0
      : (this.currentPage - 1) * this.pageSize + 1;
  }

  // Ending record number
  get endRecord(): number {
    return Math.min(
      this.currentPage * this.pageSize,
      this.filteredLocations.length
    );
  }

  // Change page
  changePage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
    }
  }

  // Pagination page numbers
  get pages(): number[] {
    return Array.from(
      { length: this.totalPages },
      (_, index) => index + 1
    );
  }

  // Track rows
  trackByLocationId(
    index: number,
    location: ClientGSTLocation
  ): number {
    return location.gstLocationId;
  }
}