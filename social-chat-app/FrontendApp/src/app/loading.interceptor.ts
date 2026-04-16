import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { finalize } from 'rxjs/operators';
import { LoadingService } from './services/loading/loading';

let peticionesActivas = 0;

export const loadingInterceptor: HttpInterceptorFn = (req, next) => {
  const loadingService = inject(LoadingService);

  peticionesActivas++;
  // 🟢 Envolvemos el encendido en un setTimeout para evitar el NG0100
  setTimeout(() => loadingService.isLoading.next(true));

  return next(req).pipe(
    finalize(() => {
      peticionesActivas--;
      if (peticionesActivas === 0) {
        // 🟢 Envolvemos el apagado también en un setTimeout
        setTimeout(() => loadingService.isLoading.next(false));
      }
    })
  );
};