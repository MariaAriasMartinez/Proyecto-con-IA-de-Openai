import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  private http = inject(HttpClient);
  // Asegúrate de que el puerto 56457 es el de tu backend de C#
  private apiUrl = 'https://localhost:56457/api/users'; 

  private getHeaders() {
    const token = localStorage.getItem('token');
    return new HttpHeaders({
      'Authorization': `Bearer ${token}`
    });
  }

  getMiPerfil(): Observable<any> {
    return this.http.get(`${this.apiUrl}/profile`, { headers: this.getHeaders() });
  }

  actualizarPerfil(datosActualizados: FormData) {
    return this.http.put<any>(`${this.apiUrl}/profile`, datosActualizados);
  }
}