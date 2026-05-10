import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { catchError, throwError } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const message =
        typeof error.error === 'object' && error.error && 'error' in error.error
          ? String((error.error as { error?: string }).error)
          : error.message;
      console.error('HTTP lỗi:', message, error);
      return throwError(() => error);
    })
  );
};
