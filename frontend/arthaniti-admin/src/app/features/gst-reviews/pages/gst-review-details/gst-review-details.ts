import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { GSTReviewService } from '../../../../core/services/gst-review.service';
import { GSTReview } from '../../../../core/models/gst-review.model';

@Component({
  selector: 'app-gst-review-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './gst-review-details.html',
  styleUrl: './gst-review-details.css'
})
export class GSTReviewDetailsComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly service = inject(GSTReviewService);
  review: GSTReview | null = null;
  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!Number.isSafeInteger(id) || id <= 0) {
      this.errorMessage = 'Invalid GST review ID.';
      this.loading = false;
      return;
    }
    this.service.getById(id).subscribe({
      next: response => { this.review = response.data ?? null; this.loading = false; },
      error: error => { this.errorMessage = error?.error?.message || 'Unable to load GST review details.'; this.loading = false; }
    });
  }

  decisionClass(): string {
    const decision = this.review?.decision;
    return decision === 'Approved' ? 'approved' : decision === 'Rejected' ? 'rejected'
      : decision === 'ChangesRequested' ? 'changes' : 'pending';
  }
}
