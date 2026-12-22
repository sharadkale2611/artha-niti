import { CommonModule } from '@angular/common';
import {
  ChangeDetectorRef,
  Component,
  OnInit,
  inject
} from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import {
  finalize,
  TimeoutError,
  timeout
} from 'rxjs';


import { TaxRateService } from '../../../../core/services/tax-rate.service';

import{TaxRateResponseDto} from '../../../../core/models/tax-rate.model';

@Component({
  selector: 'app-tax-rate-details',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './tax-rate-details.html',
  styleUrl: './tax-rate-details.css'
})
export class TaxRateDetailsComponent implements OnInit {

  private readonly taxRateService = inject(TaxRateService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  taxRate: TaxRateResponseDto | null = null;

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.loadDetails();
  }

  loadDetails(): void {

    const id = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!id || id <= 0) {
      this.errorMessage = 'Invalid tax rate ID.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';

    this.taxRateService.getById(id)
      .pipe(
        timeout({ first: 15000 }),
        finalize(() => {
          this.loading = false;
          this.cdr.markForCheck();
        })
      )
      .subscribe({

        next: data => {
          this.taxRate = data;
        },

        error: error => {
          if (error instanceof TimeoutError) {
            this.errorMessage = 'Request timed out.';
          } else {
            this.errorMessage =
              error?.error?.message ||
              'Unable to load tax rate details.';
          }
        }

      });
  }

  goBack(): void {
    this.router.navigate(['../'], {
      relativeTo: this.route
    });
  }

  editTaxRate(): void {
    if (this.taxRate) {
      this.router.navigate(['../'], {
        relativeTo: this.route,
        queryParams: {
          edit: this.taxRate.taxRateId
        }
      });
    }
  }

  get status(): string {
    return this.taxRate?.isActive ? 'Active' : 'Inactive';
  }
}