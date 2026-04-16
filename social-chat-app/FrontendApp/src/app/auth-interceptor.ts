import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  // 1. Buscamos el token que guardamos al hacer Login
  const token = localStorage.getItem('token'); 

  // 2. Si el token existe, clonamos la petición y le añadimos el Header de Authorization
  if (token) {
    const cloned = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
    // Enviamos la petición clonada con el token
    return next(cloned);
  }

  // 3. Si no hay token (ej: en el Login), enviamos la petición original
  return next(req);
};