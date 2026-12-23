import { HttpErrorResponse } from '@angular/common/http';

export function extractErrorMessage(err: unknown, fallback = 'An unexpected error occurred.'): string {
  if (err instanceof HttpErrorResponse) {
    if (err.status === 0) {
      return 'Unable to connect to the HelpDesk API server. Ensure the backend is running on http://localhost:5181.';
    }
    if (err.status === 401) {
      return err.error?.message || 'Your session has expired. Please sign in again.';
    }
    if (err.status === 403) {
      return err.error?.message || 'You do not have permission to perform this action.';
    }
    if (err.error?.errors && typeof err.error.errors === 'object') {
      const messages = Object.values(err.error.errors).flat() as string[];
      if (messages.length > 0) {
        return messages.join(' ');
      }
    }
    if (typeof err.error?.message === 'string' && err.error.message.trim()) {
      return err.error.message;
    }
    if (typeof err.error === 'string' && err.error.trim()) {
      return err.error;
    }
    return fallback;
  }

  if (err instanceof Error && err.message) {
    return err.message;
  }
  return fallback;
}

export function isForbiddenError(err: unknown): boolean {
  return err instanceof HttpErrorResponse && err.status === 403;
}
