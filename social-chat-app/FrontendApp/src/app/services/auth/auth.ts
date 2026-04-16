import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { LoginRequest, RegisterRequest, AuthResponse } from '../../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  // ⚠️ IMPORTANTE: Cambia este puerto por el que use tu API en Swagger cuando la vuelvas a encender
  private apiUrl = 'https://localhost:56457/api/auth'; 

  constructor(private http: HttpClient) { }

  // Método para Iniciar Sesión
  login(data: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/login`, data).pipe(
      // 'tap' nos permite hacer algo con la respuesta antes de devolverla al componente
      tap(response => {
        if (response.token) {
          // Guardamos el token en el navegador para usarlo luego
          localStorage.setItem('token', response.token); 
        }
      })
    );
  }

  // Método para Registrarse
  register(data: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/register`, data);
  }

  // Método para obtener el token guardado (lo usaremos para los Posts y el Chat)
  getToken(): string | null {
    return localStorage.getItem('token');
  }

  // Método para cerrar sesión
  logout(): void {
    localStorage.removeItem('token');
  }
}