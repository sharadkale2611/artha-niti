import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';

import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { AuthService } from '../../../core/services/auth.service';
import { StaffService } from '../../../core/services/staff.service';

import type {
  StaffResponseDto
} from '../../../core/models/staff.model';

interface AttendanceSummary {
  presentDays: number | null;
  absentDays: number | null;
  workingHours: number | null;
  status: string;
}

interface TodayAttendance {
  checkInTime: string | null;
  checkOutTime: string | null;
  workingHours: number | null;
}

@Component({
  selector: 'app-staff-dashboard',
  standalone: true,
  imports: [DatePipe, RouterLink],
  templateUrl: './staff-dashboard.html',
  styleUrl: './staff-dashboard.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StaffDashboard implements OnInit {

  private readonly authService = inject(AuthService);
  private readonly staffService = inject(StaffService);

  readonly user = this.authService.getStoredUser();

  readonly today = new Date();

  readonly loading = signal(false);
  readonly error = signal('');

  readonly staff = signal<StaffResponseDto | null>(null);

  readonly staffName = computed(() => {
    const staff = this.staff();

    return staff
      ? `${staff.firstName} ${staff.lastName}`.trim()
      : this.user?.fullName ?? 'Staff';
  });

  readonly employeeCode = computed(() =>
    this.staff()?.employeeCode ?? '—'
  );

  readonly employmentType = computed(() =>
    this.staff()?.employmentType ?? '—'
  );

  readonly employmentStatus = computed(() => {
    const staff = this.staff();

    if (!staff) {
      return '—';
    }

    return staff.isActive ? 'Active' : 'Inactive';
  });

  readonly initials = computed(() =>
    this.staffName()
      .trim()
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map(name => name.charAt(0).toUpperCase())
      .join('')
  );

  // Attendance API integration pending.
  readonly attendanceApiReady = signal(false);

  readonly attendanceSummary = signal<AttendanceSummary>({
    presentDays: null,
    absentDays: null,
    workingHours: null,
    status: 'Unavailable',
  });

  readonly todayAttendance = signal<TodayAttendance>({
    checkInTime: null,
    checkOutTime: null,
    workingHours: null,
  });

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);
    this.error.set('');
    this.staff.set(null);

    this.staffService
      .getMyProfile()
      .pipe(
        finalize(() => this.loading.set(false))
      )
      .subscribe({
        next: response => {
          this.staff.set(response);
        },

        error: err => {
          this.error.set(
            err?.error?.message ||
            err?.message ||
            'Unable to load staff dashboard.'
          );
        }
      });
  }
}