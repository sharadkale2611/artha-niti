import {
  ChangeDetectionStrategy,
  Component,
  computed,
  signal,
} from '@angular/core';

import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

interface AttendanceRecord {
  attendanceId: number;
  attendanceDate: string;
  checkInTime: string | null;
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

@Component({
  selector: 'app-staff-attendance',
  standalone: true,
  imports: [DatePipe, FormsModule, RouterLink],
  templateUrl: './staff-attendance.html',
  styleUrl: './staff-attendance.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StaffAttendance {

  readonly today = new Date();

  readonly currentMonth =
    `${this.today.getFullYear()}-${String(
      this.today.getMonth() + 1
    ).padStart(2, '0')}`;

  readonly selectedMonth = signal(this.currentMonth);

  readonly loading = signal(false);

  readonly error = signal('');

  readonly attendanceApiReady = signal(false);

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
    this.attendanceApiReady() &&
    !this.loading() &&
    !this.todayAttendance()?.checkInTime
  );

  readonly canCheckOut = computed(() =>
    this.attendanceApiReady() &&
    !this.loading() &&
    !!this.todayAttendance()?.checkInTime &&
    !this.todayAttendance()?.checkOutTime
  );

  onMonthChange(month: string): void {
    if (!month || month > this.currentMonth) {
      return;
    }

    this.selectedMonth.set(month);
  }

  resetFilter(): void {
    this.selectedMonth.set(this.currentMonth);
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