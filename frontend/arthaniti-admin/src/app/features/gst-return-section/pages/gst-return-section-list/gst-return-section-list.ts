
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  GSTReturnSectionResponseDto
} from '../../../../core/models/gst-return-section.model';

import {
  GSTReturnSectionService
} from '../../../../core/services/gst-return-section.service';

import {
  GSTReturnSectionDialogComponent
} from '../gst-return-section-dialog/gst-return-section-dialog';

type DialogMode = 'add' | 'edit' | 'view';
type StatusFilter = 'All' | 'Active' | 'Inactive';

@Component({
  selector: 'app-gst-return-section-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    GSTReturnSectionDialogComponent
  ],
  templateUrl: './gst-return-section-list.html',
  styleUrls: ['./gst-return-section-list.css']
})
export class GSTReturnSectionListComponent implements OnInit {

  sections: GSTReturnSectionResponseDto[] = [];
  filteredSections: GSTReturnSectionResponseDto[] = [];

  loading = false;
  searchText = '';
  statusFilter: StatusFilter = 'All';

  currentPage = 1;
  pageSize = 10;

  showDialog = false;
  dialogMode: DialogMode = 'add';

  selectedSection: GSTReturnSectionResponseDto | null = null;

  constructor(
    private sectionService: GSTReturnSectionService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadSections();
  }

  loadSections(): void {
    this.loading = true;

    this.sectionService.getAll().subscribe({
      next: (response) => {
        if (response?.success && response.data) {
          this.sections = response.data.filter(x => !x.isDeleted);
        } else {
          this.sections = [];
        }

        this.applyFilters();
        this.loading = false;
        this.cdr.markForCheck();
      },
      error: (error) => {
        console.error('GST Return Sections loading error:', error);
        this.sections = [];
        this.filteredSections = [];
        this.loading = false;
        alert(error?.error?.message || 'Unable to load GST Return Sections.');
        this.cdr.markForCheck();
      }
    });
  }

  applyFilters(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredSections = this.sections.filter(section => {

      const matchesSearch =
        !search ||
        section.sectionCode?.toLowerCase().includes(search) ||
        section.sectionName?.toLowerCase().includes(search) ||
        section.supplyType?.toLowerCase().includes(search) ||
        section.otherDetails?.toLowerCase().includes(search) ||
        section.gstReturnId.toString().includes(search);

      const matchesStatus =
        this.statusFilter === 'All' ||
        (this.statusFilter === 'Active' && section.isActive) ||
        (this.statusFilter === 'Inactive' && !section.isActive);

      return matchesSearch && matchesStatus;
    });

    this.currentPage = 1;
  }

  get paginatedSections(): GSTReturnSectionResponseDto[] {
    const start = (this.currentPage - 1) * this.pageSize;

    return this.filteredSections.slice(
      start,
      start + this.pageSize
    );
  }

  get totalPages(): number {
    return Math.max(1, Math.ceil(this.filteredSections.length / this.pageSize));
  }

  get activeCount(): number {
    return this.sections.filter(x => x.isActive).length;
  }

  get inactiveCount(): number {
    return this.sections.filter(x => !x.isActive).length;
  }

  get totalTaxableValue(): number {
    return this.sections.reduce(
      (total, item) => total + item.taxableValue,
      0
    );
  }

  changePage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
    }
  }

  openAddDialog(): void {
    this.selectedSection = null;
    this.dialogMode = 'add';
    this.showDialog = true;
  }

  openEditDialog(section: GSTReturnSectionResponseDto): void {
    this.selectedSection = { ...section };
    this.dialogMode = 'edit';
    this.showDialog = true;
  }

  openViewDialog(section: GSTReturnSectionResponseDto): void {
    this.selectedSection = { ...section };
    this.dialogMode = 'view';
    this.showDialog = true;
  }

  closeDialog(): void {
    this.showDialog = false;
    this.selectedSection = null;
  }

  onSaved(): void {
    this.closeDialog();
    this.loadSections();
  }

  refresh(): void {
    this.searchText = '';
    this.statusFilter = 'All';
    this.currentPage = 1;
    this.loadSections();
  }

  deleteSection(section: GSTReturnSectionResponseDto): void {
    const confirmed = confirm(
      `Are you sure you want to delete section "${section.sectionCode}"?`
    );

    if (!confirmed) {
      return;
    }

    this.sectionService.delete(section.gstReturnSectionId).subscribe({
      next: (response) => {
        if (response?.success && response.data) {
          alert('GST Return Section deleted successfully.');
          this.loadSections();
        } else {
          alert(response?.message || 'Unable to delete GST Return Section.');
        }
      },
      error: (error) => {
        console.error('Delete error:', error);
        alert(error?.error?.message || 'Error deleting GST Return Section.');
      }
    });
  }

  trackById(
    index: number,
    item: GSTReturnSectionResponseDto
  ): number {
    return item.gstReturnSectionId;
  }
}
