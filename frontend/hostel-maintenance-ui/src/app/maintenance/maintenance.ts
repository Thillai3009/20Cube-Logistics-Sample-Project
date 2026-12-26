import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MaintenanceRequest } from '../models/maintenance-request';
import { MaintenanceRequestService } from '../services/maintenance-request.service';

@Component({
  selector: 'app-maintenance',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './maintenance.html',
  styleUrl: './maintenance.css'
})
export class Maintenance implements OnInit {

  requests: MaintenanceRequest[] = [];

  request: MaintenanceRequest = this.emptyRequest();

  isEditing = false;
  editingId: number | null = null;
  errorMessage = '';
  successMessage = '';

  constructor(
  private maintenanceService: MaintenanceRequestService,
  private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.loadRequests();
  }

  emptyRequest(): MaintenanceRequest {
    return {
      requestCode: '',
      studentName: '',
      roomNumber: '',
      issue: '',
      status: 'Pending'
    };
  }

  loadRequests(): void {
    this.maintenanceService.getAll().subscribe({
      next: (data) => {
        this.requests = data;
        this.errorMessage = '';
      },
      error: () => {
        this.errorMessage = 'Unable to load requests. Please check the backend.';
      }
    });
  }

  saveRequest(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (this.isEditing && this.editingId !== null) {

      this.maintenanceService.update(this.editingId, this.request).subscribe({
        next: () => {
          this.successMessage = 'Request updated successfully.';
          this.resetForm();
          this.loadRequests();
        },
        error: (error) => {
          this.errorMessage = error.error || 'Unable to update request.';
        }
      });

    } else {

      this.maintenanceService.create(this.request).subscribe({
        next: () => {
          this.successMessage = 'Request added successfully.';
          this.resetForm();
          this.loadRequests();
        },
        error: (error) => {
          console.log('Duplicate Error:', error);
          if (error.status === 400) {
            this.errorMessage = 'Request code already exists. Please use a different code.';
          } else {
            this.errorMessage = 'Unable to add request. Please try again.';
          }
          this.cdr.markForCheck();
          console.log('Error Message Set:', this.errorMessage); 
        }
      });

    }
  }

  editRequest(item: MaintenanceRequest): void {
    this.request = { ...item };
    this.isEditing = true;
    this.editingId = item.id ?? null;
    this.successMessage = '';
    this.errorMessage = '';
  }

  deleteRequest(id: number): void {
    if (!confirm('Are you sure you want to delete this request?')) {
      return;
    }

    this.maintenanceService.delete(id).subscribe({
      next: () => {
        this.successMessage = 'Request deleted successfully.';
        this.loadRequests();
      },
      error: () => {
        this.errorMessage = 'Unable to delete request.';
      }
    });
  }

  resetForm(): void {
    this.request = this.emptyRequest();
    this.isEditing = false;
    this.editingId = null;
  }
}