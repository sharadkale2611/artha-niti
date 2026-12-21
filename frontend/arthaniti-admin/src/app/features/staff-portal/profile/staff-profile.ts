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

@Component({
  selector: 'app-staff-profile',
  standalone: true,
  imports: [DatePipe, RouterLink],
  templateUrl: './staff-profile.html',
  styleUrl: './staff-profile.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StaffProfile implements OnInit {

  private readonly authService = inject(AuthService);
  private readonly staffService = inject(StaffService);

  readonly user = this.authService.getStoredUser();

  readonly loading = signal(false);
  readonly error = signal('');

  readonly profile = signal<StaffResponseDto | null>(null);

  readonly staffName = computed(() => {
    const staff = this.profile();

    return staff
      ? `${staff.firstName} ${staff.lastName}`.trim()
      : this.user?.fullName ?? 'Staff';
  });

  readonly staffRole =
    this.user?.roles?.join(', ') ?? 'Unknown';

  readonly initials = computed(() =>
    this.staffName()
      .trim()
      .split(/\s+/)
      .filter(Boolean)
      .slice(0, 2)
      .map(name => name.charAt(0).toUpperCase())
      .join('')
  );

  readonly employmentStatus = computed(() => {
    const staff = this.profile();

    if (!staff) {
      return '—';
    }

    return staff.isActive ? 'Active' : 'Inactive';
  });

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {

    if (this.loading()) {
      return;
    }

    this.loading.set(true);
    this.error.set('');
    this.profile.set(null);

    this.staffService
      .getMyProfile()
      .pipe(
        finalize(() => this.loading.set(false))
      )
      .subscribe({
        next: response => {
          this.profile.set(response);
        },

        error: err => {
          this.error.set(
            err?.error?.message ||
            err?.message ||
            'Unable to load staff profile.'
          );
        }
      });
  }
}