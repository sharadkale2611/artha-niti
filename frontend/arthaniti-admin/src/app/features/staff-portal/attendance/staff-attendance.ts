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
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Observable, finalize } from 'rxjs';
import { environment } from '../../../../environments/environment';

interface AttendanceRecord {
  attendanceId: number;
  attendanceDate: string;
  checkInTime: string;
  checkOutTime: string | null;
  workingHours: number | null;
  status: string;
}

interface AttendanceSummary {
  presentDays: number | null;
  absentDays: number | null;
  halfDays: number | null;
  totalWorkingHours: number | null;
}

interface AttendanceApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[];
}

@Component({
  selector: 'app-staff-attendance',
  standalone: true,
  imports: [DatePipe, FormsModule, RouterLink],
  templateUrl: './staff-attendance.html',
  styleUrl: './staff-attendance.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StaffAttendance implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/StaffAttendance`;
  private pendingRequests = 0;

  readonly today = new Date();

  readonly currentMonth =
    `${this.today.getFullYear()}-${String(
      this.today.getMonth() + 1
    ).padStart(2, '0')}`;

  readonly selectedMonth = signal(this.currentMonth);

  readonly loading = signal(false);

  readonly actionInProgress = signal(false);

  readonly attendanceAction =
    signal<'check-in' | 'check-out' | null>(null);
  readonly successMessage = signal('');
  readonly error = signal('');

  readonly showCheckOutConfirmation = signal(false);
  readonly todayAttendance =
    signal<AttendanceRecord | null>(null);

  readonly attendanceRecords =
    signal<AttendanceRecord[]>([]);

  readonly summary = signal<AttendanceSummary>({
    presentDays: null,
    absentDays: null,
    halfDays: null,
    totalWorkingHours: null,
  });

  readonly filteredRecords = computed(() =>
    this.attendanceRecords().filter(record =>
      record.attendanceDate.startsWith(
        this.selectedMonth()
      )
    )
  );

  readonly canCheckIn = computed(() =>
    !this.loading() &&
    !this.actionInProgress() &&
    !this.todayAttendance()?.checkInTime
  );

  readonly canCheckOut = computed(() =>
    !this.loading() &&
    !this.actionInProgress() &&
    !!this.todayAttendance()?.checkInTime &&
    !this.todayAttendance()?.checkOutTime
  );

  ngOnInit(): void {
    this.loadToday();
    this.loadMonthData();
  }

  onMonthChange(month: string): void {
    if (!month || month > this.currentMonth) {
      return;
    }

    this.selectedMonth.set(month);
    this.error.set('');
    this.loadMonthData(true);
  }

  resetFilter(): void {
    this.selectedMonth.set(this.currentMonth);
    this.error.set('');
    this.loadMonthData(true);
  }

  checkIn(): void {
    if (!this.canCheckIn()) {
      return;
    }

    this.actionInProgress.set(true);
    this.attendanceAction.set('check-in');
    this.error.set('');
    this.successMessage.set('');

    this.request(
      this.http.post<AttendanceApiResponse<AttendanceRecord>>(
        `${this.apiUrl}/check-in`,
        {}
      ),
      record => {
        this.todayAttendance.set(record);
        this.successMessage.set('Checked in successfully.');
        this.refreshAttendance();
      },
      () => {
        this.actionInProgress.set(false);
        this.attendanceAction.set(null);
      }
    );
  }

  openCheckOutConfirmation(): void {
    if (!this.canCheckOut()) {
      return;
    }

    this.showCheckOutConfirmation.set(true);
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

    this.actionInProgress.set(true);
    this.attendanceAction.set('check-out');

    this.error.set('');
    this.successMessage.set('');

    this.request(
      this.http.post<AttendanceApiResponse<AttendanceRecord>>(
        `${this.apiUrl}/check-out`,
        {}
      ),
      record => {
        this.todayAttendance.set(record);
        this.successMessage.set('Checked out successfully.');
        this.refreshAttendance();
      },
      () => {
        this.actionInProgress.set(false);
        this.attendanceAction.set(null);
      }
    );
  }

  private loadToday(): void {
    this.request(
      this.http.get<
        AttendanceApiResponse<AttendanceRecord | null>
      >(`${this.apiUrl}/today`),
      record => this.todayAttendance.set(record)
    );
  }

  private refreshAttendance(): void {
    this.loadToday();
    this.loadMonthData();
  }

  private loadMonthData(clearCurrent = false): void {
    if (clearCurrent) {
      this.attendanceRecords.set([]);
      this.summary.set({
        presentDays: null,
        absentDays: null,
        halfDays: null,
        totalWorkingHours: null,
      });
    }

    const selectedMonth = this.selectedMonth();
    const month = encodeURIComponent(selectedMonth);
    this.request(
      this.http.get<
        AttendanceApiResponse<AttendanceRecord[]>
      >(`${this.apiUrl}/history?month=${month}`),
      records => {
        if (this.selectedMonth() === selectedMonth) {
          this.attendanceRecords.set(records);
        }
      }
    );
    this.request(
      this.http.get<
        AttendanceApiResponse<AttendanceSummary>
      >(`${this.apiUrl}/summary?month=${month}`),
      summary => {
        if (this.selectedMonth() === selectedMonth) {
          this.summary.set(summary);
        }
      }
    );
  }

  private request<T>(
    request: Observable<AttendanceApiResponse<T>>,
    onSuccess: (data: T) => void,
    onComplete?: () => void
  ): void {
    this.pendingRequests += 1;
    this.loading.set(true);

    request.pipe(
      finalize(() => {
        this.pendingRequests -= 1;
        this.loading.set(this.pendingRequests > 0);
        onComplete?.();
      })
    ).subscribe({
      next: response => {
        if (!response.success) {
          this.error.set(
            response.message || 'Unable to load attendance.'
          );
          return;
        }

        onSuccess(response.data);
      },
      error: (error: HttpErrorResponse) => {
        this.error.set(
          error.error?.message ||
          error.message ||
          'Unable to load attendance.'
        );
      },
    });
  }

  getStatusClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'present':
        return 'status-present';

      case 'absent':
        return 'status-absent';

      case 'half day':
      case 'halfday':
        return 'status-halfday';

      case 'leave':
        return 'status-leave';

      case 'holiday':
        return 'status-holiday';

      default:
        return 'status-default';
    }
  }
}