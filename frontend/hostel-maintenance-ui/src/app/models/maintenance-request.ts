export interface MaintenanceRequest {
  id?: number;
  requestCode: string;
  studentName: string;
  roomNumber: string;
  issue: string;
  status: string;
  createdAt?: string;
}