import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';

import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Observable, finalize } from 'rxjs';

import { AuthService } from '../../../core/services/auth.service';
import { StaffService } from '../../../core/services/staff.service';
import { environment } from '../../../../environments/environment';

import type {
  StaffResponseDto
} from '../../../core/models/staff.model';

interface AttendanceSummary {
  presentDays: number | null;
  absentDays: number | null;
  halfDays: number | null;
  totalWorkingHours: number | null;
}

interface AttendanceRecord {
  attendanceDate: string;
  checkInTime: string;
  checkOutTime: string | null;
  workingHours: number | null;
  status: string;
}

interface AttendanceApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[];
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
  private readonly http = inject(HttpClient);
  private readonly attendanceApiUrl =
    `${environment.apiUrl}/StaffAttendance`;
  private pendingAttendanceRequests = 0;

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

  readonly attendanceLoading = signal(false);
  readonly attendanceActionInProgress = signal(false);
  readonly attendanceAction =
    signal<'check-in' | 'check-out' | null>(null);
  readonly attendanceError = signal('');
  readonly attendanceSuccessMessage = signal('');
  readonly showCheckOutConfirmation = signal(false);
  readonly attendanceSummary = signal<AttendanceSummary>({
    presentDays: null,
    absentDays: null,
    halfDays: null,
    totalWorkingHours: null,
  });

  readonly todayAttendance = signal<AttendanceRecord | null>(null);

  readonly todayAttendanceStatus = computed(() =>
    this.todayAttendance()?.status ??
    (this.attendanceLoading() ? 'Loading' : 'Not checked in')
  );

  readonly canCheckIn = computed(() =>
    !this.attendanceLoading() &&
    !this.attendanceActionInProgress() &&
    !this.todayAttendance()?.checkInTime
  );

  readonly canCheckOut = computed(() =>
    !this.attendanceLoading() &&
    !this.attendanceActionInProgress() &&
    !!this.todayAttendance()?.checkInTime &&
    !this.todayAttendance()?.checkOutTime
  );

  ngOnInit(): void {
    this.loadDashboard();
    this.loadAttendance();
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

  loadAttendance(): void {
    this.attendanceError.set('');
    this.loadTodayAttendance();
    this.loadMonthlySummary();
  }

  checkIn(): void {
    if (!this.canCheckIn()) {
      return;
    }

    this.attendanceActionInProgress.set(true);
    this.attendanceAction.set('check-in');
    this.attendanceError.set('');
    this.attendanceSuccessMessage.set('');

    this.requestAttendance(
      this.http.post<AttendanceApiResponse<AttendanceRecord>>(
        `${this.attendanceApiUrl}/check-in`,
        {}
      ),
      record => {
        this.todayAttendance.set(record);
        this.attendanceSuccessMessage.set('Checked in successfully.');
        this.refreshAttendance();
      },
      () => {
        this.attendanceActionInProgress.set(false);
        this.attendanceAction.set(null);
      }
    );
  }

  openCheckOutConfirmation(): void {
    if (this.canCheckOut()) {
      this.showCheckOutConfirmation.set(true);
    }
  }

  closeCheckOutConfirmation(): void {
    this.showCheckOutConfirmation.set(false);
  }

  confirmCheckOut(): void {
    if (!this.showCheckOutConfirmation()) {
      return;
    }

    this.showCheckOutConfirmation.set(false);
    this.checkOut();
  }

  private checkOut(): void {
    if (!this.canCheckOut()) {
      return;
    }

    this.attendanceActionInProgress.set(true);
    this.attendanceAction.set('check-out');
    this.attendanceError.set('');
    this.attendanceSuccessMessage.set('');

    this.requestAttendance(
      this.http.post<AttendanceApiResponse<AttendanceRecord>>(
        `${this.attendanceApiUrl}/check-out`,
        {}
      ),
      record => {
        this.todayAttendance.set(record);
        this.attendanceSuccessMessage.set('Checked out successfully.');
        this.refreshAttendance();
      },
      () => {
        this.attendanceActionInProgress.set(false);
        this.attendanceAction.set(null);
      }
    );
  }

  private refreshAttendance(): void {
    this.loadTodayAttendance();
    this.loadMonthlySummary();
  }

  private loadTodayAttendance(): void {
    this.requestAttendance(
      this.http.get<
        AttendanceApiResponse<AttendanceRecord | null>
      >(`${this.attendanceApiUrl}/today`),
      record => this.todayAttendance.set(record)
    );
  }

  private loadMonthlySummary(): void {
    const month = `${this.today.getFullYear()}-${String(
      this.today.getMonth() + 1
    ).padStart(2, '0')}`;

    this.requestAttendance(
      this.http.get<
        AttendanceApiResponse<AttendanceSummary>
      >(`${this.attendanceApiUrl}/summary?month=${month}`),
      summary => this.attendanceSummary.set(summary)
    );
  }

  private requestAttendance<T>(
    request: Observable<AttendanceApiResponse<T>>,
    onSuccess: (data: T) => void,
    onComplete?: () => void
  ): void {
    this.pendingAttendanceRequests += 1;
    this.attendanceLoading.set(true);

    request.pipe(
      finalize(() => {
        this.pendingAttendanceRequests -= 1;
        this.attendanceLoading.set(
          this.pendingAttendanceRequests > 0
        );
        onComplete?.();
      })
    ).subscribe({
      next: response => {
        if (!response.success) {
          this.attendanceError.set(
            response.message || 'Unable to load attendance.'
          );
          return;
        }

        onSuccess(response.data);
      },
      error: (error: HttpErrorResponse) => {
        this.attendanceError.set(
          error.error?.message ||
          error.message ||
          'Unable to load attendance.'
        );
      },
    });
  }
}